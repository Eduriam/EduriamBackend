using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Eduriam.Application.Energy;
using Eduriam.Application.Identity;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Options;
using Eduriam.Data.Enums;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Eduriam.Application.Services.Implementations;

public class GoogleAuthService(
    IDistributedCache cache,
    IHttpClientFactory httpClientFactory,
    IOptions<GoogleAuthOptions> googleAuthOptions,
    UserManager<User> userManager,
    AppDbContext dbContext,
    ITokenService tokenService,
    IEmailService emailService,
    IUsernameGeneratorService usernameGenerator,
    IUserDefaultShopItemsService userDefaultShopItemsService) : IGoogleAuthService
{
    private const int StateLength = 32;
    private const int CodeVerifierLength = 32;
    private const int CacheExpirationMinutes = 10;
    private const string CacheKeyPrefix = "google_auth:";
    private const string AuthCodeCacheKeyPrefix = "google_auth_exchange:";
    private const int AuthCodeExpirationSeconds = 120;

    private readonly ConfigurationManager<OpenIdConnectConfiguration> _oidcConfigManager = new(
        googleAuthOptions.Value.OidcDiscoveryUrl,
        new OpenIdConnectConfigurationRetriever(),
        new HttpDocumentRetriever());

    public async Task<GoogleAuthUrlResponseModel> GetAuthorizationUrlAsync()
    {
        var state = GenerateRandomStringBase64Url(StateLength);
        var codeVerifier = GenerateRandomStringBase64Url(CodeVerifierLength);
        var codeChallenge = ComputeCodeChallenge(codeVerifier);

        await SetCacheEntryAsync(
            $"{CacheKeyPrefix}{state}",
            new GoogleAuthCacheEntry { CodeVerifier = codeVerifier },
            TimeSpan.FromMinutes(CacheExpirationMinutes));

        var options = googleAuthOptions.Value;
        var queryParams = new Dictionary<string, string>
        {
            ["client_id"] = options.ClientId,
            ["redirect_uri"] = options.RedirectUri,
            ["response_type"] = "code",
            ["scope"] = "openid email profile",
            ["state"] = state,
            ["code_challenge"] = codeChallenge,
            ["code_challenge_method"] = "S256"
        };

        var queryString = string.Join("&", queryParams.Select(
            kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}"));

        var authorizationUrl = $"{options.AuthorizationEndpoint}?{queryString}";

        return new GoogleAuthUrlResponseModel { AuthorizationUrl = authorizationUrl };
    }

    public async Task<string> HandleCallbackAsync(string code, string state)
    {
        var cacheEntry = await GetAndRemoveCacheEntryAsync<GoogleAuthCacheEntry>(
            $"{CacheKeyPrefix}{state}",
            ErrorCodes.Auth.InvalidOrExpiredState);

        var googleTokenResponse = await ExchangeCodeForTokensAsync(code, cacheEntry.CodeVerifier);
        var claims = await ValidateAndParseIdTokenAsync(googleTokenResponse.IdToken);

        var user = await ResolveUserAsync(claims);

        var authResponse = await tokenService.BuildAuthResponseAsync(user);
        await dbContext.SaveChangesAsync();

        return await IssueAuthCodeAsync(authResponse);
    }

    public async Task<AuthResponseModel> ExchangeAuthCodeAsync(string code)
    {
        return await GetAndRemoveCacheEntryAsync<AuthResponseModel>(
            $"{AuthCodeCacheKeyPrefix}{code}",
            ErrorCodes.Auth.InvalidOrExpiredAuthCode);
    }

    private async Task<GoogleTokenResponse> ExchangeCodeForTokensAsync(string code, string codeVerifier)
    {
        var options = googleAuthOptions.Value;
        var requestBody = new Dictionary<string, string>
        {
            ["code"] = code,
            ["client_id"] = options.ClientId,
            ["client_secret"] = options.ClientSecret,
            ["redirect_uri"] = options.RedirectUri,
            ["grant_type"] = "authorization_code",
            ["code_verifier"] = codeVerifier
        };

        var httpClient = httpClientFactory.CreateClient("GoogleAuth");
        var response = await httpClient.PostAsync(
            options.TokenEndpoint,
            new FormUrlEncodedContent(requestBody));

        if (!response.IsSuccessStatusCode)
            throw new HandledException(ErrorCodes.Auth.GoogleTokenExchangeFailed);

        return (await response.Content.ReadFromJsonAsync<GoogleTokenResponse>())!;
    }

    private async Task<GoogleIdTokenClaims> ValidateAndParseIdTokenAsync(string idToken)
    {
        var config = await _oidcConfigManager.GetConfigurationAsync(CancellationToken.None);

        var validationParameters = new TokenValidationParameters
        {
            ValidIssuers = googleAuthOptions.Value.ValidIssuers,
            ValidAudience = googleAuthOptions.Value.ClientId,
            IssuerSigningKeys = config.SigningKeys,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };

        var handler = new JwtSecurityTokenHandler();

        try
        {
            handler.ValidateToken(idToken, validationParameters, out var validatedToken);
            var jwt = (JwtSecurityToken)validatedToken;

            var googleId = jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value
                ?? throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
            var email = jwt.Claims.FirstOrDefault(c => c.Type == "email")?.Value
                ?? throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
            var emailVerifiedRaw = jwt.Claims.FirstOrDefault(c => c.Type == "email_verified")?.Value
                ?? throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
            if (!bool.TryParse(emailVerifiedRaw, out var emailVerified) || !emailVerified)
                throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
            var firstName = jwt.Claims.FirstOrDefault(c => c.Type == "given_name")?.Value
                ?? throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
            var lastName = jwt.Claims.FirstOrDefault(c => c.Type == "family_name")?.Value
                ?? throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);

            return new GoogleIdTokenClaims
            {
                GoogleId = googleId,
                Email = email,
                EmailVerified = emailVerified,
                FirstName = firstName,
                LastName = lastName
            };
        }
        catch (SecurityTokenException)
        {
            throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
        }
    }

    private async Task<User> ResolveUserAsync(GoogleIdTokenClaims claims)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.GoogleId == claims.GoogleId);

        if (user is not null)
            return user;

        user = await userManager.FindByEmailAsync(claims.Email);
        if (user is not null)
            return await LinkGoogleAccountAsync(user, claims);

        return await CreateGoogleUserAsync(claims);
    }

    private async Task<string> IssueAuthCodeAsync(AuthResponseModel authResponse)
    {
        var authCode = GenerateRandomStringBase64Url(32);
        await SetCacheEntryAsync(
            $"{AuthCodeCacheKeyPrefix}{authCode}",
            authResponse,
            TimeSpan.FromSeconds(AuthCodeExpirationSeconds));
        return authCode;
    }

    private async Task<T> GetAndRemoveCacheEntryAsync<T>(string cacheKey, string errorCode)
    {
        var cachedJson = await cache.GetStringAsync(cacheKey)
            ?? throw new HandledException(errorCode);

        await cache.RemoveAsync(cacheKey);

        return JsonSerializer.Deserialize<T>(cachedJson)!;
    }

    private async Task SetCacheEntryAsync<T>(string cacheKey, T value, TimeSpan absoluteExpirationRelativeToNow)
    {
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = absoluteExpirationRelativeToNow
        };

        await cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(value), cacheOptions);
    }

    private async Task<User> CreateGoogleUserAsync(GoogleIdTokenClaims claims)
    {
        var username = await usernameGenerator.GenerateUniqueUsernameAsync(claims.FirstName + claims.LastName);

        var user = new User
        {
            UserName = username,
            Email = claims.Email,
            EmailConfirmed = claims.EmailVerified,
            GoogleId = claims.GoogleId,
            Name = username,
            Energy = UserEnergyPolicy.NormalMaxEnergy,
            EnergyResetAt = DateTime.UtcNow,
            CurrentLeague = LeagueType.Iron,
        };

        var result = await userManager.CreateAsync(user);
        if (!result.Succeeded)
            throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));

        await userManager.AddToRoleAsync(user, nameof(UserRole.User));

        dbContext.Avatars.Add(new Avatar { UserId = user.Id });
        await userDefaultShopItemsService.GrantDefaultsAsync(user.Id);

        await emailService.SendExternalRegistrationEmailAsync(user.Email, claims.FirstName);

        return user;
    }

    private async Task<User> LinkGoogleAccountAsync(User user, GoogleIdTokenClaims claims)
    {
        if (!string.IsNullOrEmpty(user.GoogleId) && user.GoogleId != claims.GoogleId)
            throw new HandledException(ErrorCodes.Auth.GoogleAccountAlreadyLinked);

        user.GoogleId ??= claims.GoogleId;

        if (claims.EmailVerified && !user.EmailConfirmed)
            user.EmailConfirmed = true;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));

        if (!await userManager.IsInRoleAsync(user, nameof(UserRole.User)))
            await userManager.AddToRoleAsync(user, nameof(UserRole.User));

        return user;
    }

    private static string GenerateRandomStringBase64Url(int byteLength)
    {
        var bytes = RandomNumberGenerator.GetBytes(byteLength);
        return WebEncoders.Base64UrlEncode(bytes);
    }

    private static string ComputeCodeChallenge(string codeVerifier)
    {
        var bytes = Encoding.ASCII.GetBytes(codeVerifier);
        var hash = SHA256.HashData(bytes);
        return WebEncoders.Base64UrlEncode(hash);
    }
}
