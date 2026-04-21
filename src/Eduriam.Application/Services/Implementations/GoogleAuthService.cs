using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Eduriam.Application.Energy;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Options;
using Eduriam.Data.Enums;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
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
    IEmailService emailService) : IGoogleAuthService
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

        var cacheEntry = new GoogleAuthCacheEntry { CodeVerifier = codeVerifier };
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheExpirationMinutes)
        };

        await cache.SetStringAsync(
            $"{CacheKeyPrefix}{state}",
            JsonSerializer.Serialize(cacheEntry),
            cacheOptions);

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
        var cacheKey = $"{CacheKeyPrefix}{state}";
        var cachedJson = await cache.GetStringAsync(cacheKey)
            ?? throw new HandledException(ErrorCodes.Auth.InvalidOrExpiredState);

        await cache.RemoveAsync(cacheKey);

        var cacheEntry = JsonSerializer.Deserialize<GoogleAuthCacheEntry>(cachedJson)!;

        var googleTokenResponse = await ExchangeCodeForTokensAsync(code, cacheEntry.CodeVerifier);

        var claims = await ValidateAndParseIdTokenAsync(googleTokenResponse.IdToken);

        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.GoogleId == claims.GoogleId);

        if (user is null)
        {
            user = await CreateGoogleUserAsync(claims);
        }

        var authResponse = await tokenService.BuildAuthResponseAsync(user);
        await dbContext.SaveChangesAsync();

        var authCode = GenerateRandomStringBase64Url(32);
        var authCodeCacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(AuthCodeExpirationSeconds)
        };
        await cache.SetStringAsync(
            $"{AuthCodeCacheKeyPrefix}{authCode}",
            JsonSerializer.Serialize(authResponse),
            authCodeCacheOptions);

        return authCode;
    }

    public async Task<AuthResponseModel> ExchangeAuthCodeAsync(string code)
    {
        var cacheKey = $"{AuthCodeCacheKeyPrefix}{code}";
        var cachedJson = await cache.GetStringAsync(cacheKey)
            ?? throw new HandledException(ErrorCodes.Auth.InvalidOrExpiredAuthCode);

        await cache.RemoveAsync(cacheKey);

        return JsonSerializer.Deserialize<AuthResponseModel>(cachedJson)!;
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
            var firstName = jwt.Claims.FirstOrDefault(c => c.Type == "given_name")?.Value
                ?? throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
            var lastName = jwt.Claims.FirstOrDefault(c => c.Type == "family_name")?.Value
                ?? throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);

            return new GoogleIdTokenClaims
            {
                GoogleId = googleId,
                Email = email,
                FirstName = firstName,
                LastName = lastName
            };
        }
        catch (SecurityTokenException)
        {
            throw new HandledException(ErrorCodes.Auth.InvalidGoogleToken);
        }
    }

    private async Task<User> CreateGoogleUserAsync(GoogleIdTokenClaims claims)
    {
        var baseName = NormalizeBaseName(claims.FirstName + claims.LastName);
        var username = await GenerateUniqueUsernameAsync(baseName);

        var user = new User
        {
            UserName = username,
            Email = claims.Email,
            EmailConfirmed = true,
            GoogleId = claims.GoogleId,
            Name = username,
            Energy = UserEnergyPolicy.NormalMaxEnergy,
            EnergyResetAt = DateTime.UtcNow,
        };

        var result = await userManager.CreateAsync(user);
        if (!result.Succeeded)
            throw new HandledException(result.Errors.First().Code);

        await userManager.AddToRoleAsync(user, nameof(UserRole.User));

        dbContext.Avatars.Add(new Avatar { UserId = user.Id });

        await emailService.SendExternalRegistrationEmailAsync(user.Email, claims.FirstName);

        return user;
    }

    private static string NormalizeBaseName(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        var normalized = name.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach ( var c in normalized)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
            {
                sb.Append(c);
            }
        }

        return sb.ToString();
    }

    private async Task<string> GenerateUniqueUsernameAsync(string baseName)
    {
        int maxAttempts = 5;
        string username;
        do
        {
            if (--maxAttempts <= 0)
                throw new HandledException(ErrorCodes.Auth.FailedToGenerateUniqueUsername);

            var identifier = UserIdentifierService.GenerateRandomIdentifier();
            username = $"{baseName}{identifier}";

        } while (await dbContext.Users.AnyAsync(x => x.UserName == username));

        return username;
    }

    private static string GenerateRandomStringBase64Url(int byteLength)
    {
        var bytes = RandomNumberGenerator.GetBytes(byteLength);
        return Base64UrlEncode(bytes);
    }

    private static string ComputeCodeChallenge(string codeVerifier)
    {
        var bytes = Encoding.ASCII.GetBytes(codeVerifier);
        var hash = SHA256.HashData(bytes);
        return Base64UrlEncode(hash);
    }

    private static string Base64UrlEncode(byte[] bytes)
        => Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    private sealed class GoogleAuthCacheEntry
    {
        public string CodeVerifier { get; set; } = default!;
    }

    private sealed class GoogleTokenResponse
    {
        [JsonPropertyName("id_token")]
        public string IdToken { get; set; } = default!;

        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; } = default!;
    }

    private sealed class GoogleIdTokenClaims
    {
        public string GoogleId { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
    }
}
