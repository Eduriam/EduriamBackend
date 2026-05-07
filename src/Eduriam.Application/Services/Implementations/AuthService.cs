using Eduriam.Application.Energy;
using Eduriam.Application.Identity;
using Eduriam.Application.Models.Auth;
using System.Text;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class AuthService(AppDbContext dbContext, ICurrentUserContext userContext,
    UserManager<User> userManager, ITokenService tokenService, IEmailService emailService,
    IUsernameGeneratorService usernameGenerator, IUserDefaultShopItemsService userDefaultShopItemsService) : IAuthService
{

    public async Task<AuthResponseModel> SignUpUserAsync(RegisterUserModel model)
    {
        var generatedUsername = await usernameGenerator.GenerateUniqueUsernameAsync(model.Name);

        var result = await userManager.CreateAsync(new User()
        {
            UserName = generatedUsername,
            Email = model.Email,
            Name = model.Name,
            Energy = UserEnergyPolicy.NormalMaxEnergy,
            EnergyResetAt = DateTime.UtcNow,
            CurrentLeague = LeagueType.Iron,
        }, model.Password);

        if (!result.Succeeded)
            throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));

        var user = await FindUserByEmailOrThrowAsync(model.Email, ErrorCodes.Auth.UserNotFound);
        await EnsureUserRoleAsync(user);
        await EnsureUserProvisionedAsync(user);

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        await emailService.SendRegistrationEmailAsync(user.Id, user.Email!, confirmationToken);

        var resp = await tokenService.BuildAuthResponseAsync(user);
        await dbContext.SaveChangesAsync();
        return resp;
    }

    public async Task<AuthResponseModel> ConfirmRegistrationAsync(RegistrationConfirmModel model)
    {
        var user = await FindUserByIdOrThrowAsync(model.UserId, ErrorCodes.Auth.UserNotFound);

        var decodedToken = DecodeIdentityTokenFromUrl(model.ConfirmationToken);
        var result = await userManager.ConfirmEmailAsync(user, decodedToken);

        if (!result.Succeeded)
            throw new HandledException(ErrorCodes.Auth.EmailConfirmationTokenExpired);

        await EnsureUserRoleAsync(user);

        var resp = await tokenService.BuildAuthResponseAsync(user);
        await dbContext.SaveChangesAsync();
        return resp;
    }

    public async Task<AuthResponseModel> SignInUserAsync(LoginUserModel model)
    {
        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, model.Password))
            throw new HandledException(ErrorCodes.Auth.WrongEmailOrPassword);

        if (!user.EmailConfirmed)
            throw new HandledException(ErrorCodes.Auth.EmailNotConfirmed);

        var resp = await tokenService.BuildAuthResponseAsync(user);

        await dbContext.SaveChangesAsync();
        return resp;
    }

    public async Task<RefreshTokenRespModel> RefreshTokenAsync(string refreshToken)
    {
        var tokenHash = tokenService.HashToken(refreshToken);
        var userToken = await dbContext.UserRefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.RefreshToken == tokenHash);

        if (userToken is null || userToken.ExpirationDate < DateTime.UtcNow)
            throw new UnauthorizedException(ErrorCodes.Auth.InvalidRefreshToken);

        if (userToken.IsRevoked)
        {
            // Reuse of a revoked token indicates possible replay, so we invalidate the whole refresh-token family.
            await RevokeFamilyTokens(userToken.FamilyId);
            throw new UnauthorizedException(ErrorCodes.Auth.InvalidRefreshToken);
        }

        userToken.IsRevoked = true;

        var expiredTokens = await dbContext.UserRefreshTokens
            .Where(t => t.UserId == userToken.UserId && t.ExpirationDate < DateTime.UtcNow)
            .ToListAsync();
        dbContext.UserRefreshTokens.RemoveRange(expiredTokens);

        var authResp = await tokenService.BuildAuthResponseAsync(userToken.User, userToken.FamilyId);

        await dbContext.SaveChangesAsync();

        return new RefreshTokenRespModel
        {
            AccessToken = authResp.AccessToken,
            RefreshToken = authResp.RefreshToken
        };
    }

    private async Task RevokeFamilyTokens(Guid familyId)
    {
        var familyTokens = await dbContext.UserRefreshTokens
            .Where(t => t.FamilyId == familyId)
            .ToListAsync();
        
        foreach (var token in familyTokens)
        {
            token.IsRevoked = true;
        }
        
        await dbContext.SaveChangesAsync();
    }

    public async Task ResetPasswordAsync(ResetPasswordModel model)
    {
        var user = await FindUserByEmailOrThrowAsync(model.Email, ErrorCodes.Auth.WrongEmail);

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        await emailService.SendForgottenPasswordEmailAsync(user.Id, model.Email, token);
    }

    public async Task ChangePasswordAsync(ChangePasswordModel model)
    {
        var user = await FindUserByIdOrThrowAsync(model.UserId, ErrorCodes.Auth.UserNotFound);

        var decodedToken = DecodeIdentityTokenFromUrl(model.ResetToken);
        var result = await userManager.ResetPasswordAsync(user, decodedToken, model.Password);

        if (!result.Succeeded)
            throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));
    }

    public async Task ChangeEmailAsync(ChangeEmailModel model)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userContext.UserId)
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);
        var token = await userManager.GenerateChangeEmailTokenAsync(user, model.NewEmail);
        await emailService.SendChangeEmailAsync(user.Id, user.Email ?? string.Empty, model.NewEmail, token);
    }

    public async Task ResendEmailConfirmationAsync(ResendEmailConfirmationModel model)
    {
        var user = await FindUserByIdOrThrowAsync(model.UserId, ErrorCodes.Auth.UserNotFound);

        if (user.EmailConfirmed)
            return;

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        await emailService.SendRegistrationEmailAsync(user.Id, user.Email!, confirmationToken);
    }

    public async Task ChangeEmailConfirmAsync(ChangeEmailConfirmModel model)
    {
        var user = await FindUserByIdOrThrowAsync(model.UserId, ErrorCodes.Auth.UserNotFound);

        var decodedToken = DecodeIdentityTokenFromUrl(model.Token);
        var result = await userManager.ChangeEmailAsync(user, model.NewEmail, decodedToken);

        if (!result.Succeeded)
            throw new HandledException(IdentityErrorMapper.ToAppErrorCode(result.Errors.First().Code));
    }

    private static string DecodeIdentityTokenFromUrl(string token)
    {
        var bytes = WebEncoders.Base64UrlDecode(token);
        return Encoding.UTF8.GetString(bytes);
    }

    private async Task<User> FindUserByEmailOrThrowAsync(string email, string errorCode)
        => await userManager.FindByEmailAsync(email)
            ?? throw new HandledException(errorCode);

    private async Task<User> FindUserByIdOrThrowAsync(int userId, string errorCode)
        => await userManager.FindByIdAsync(userId.ToString())
            ?? throw new HandledException(errorCode);

    private async Task EnsureUserRoleAsync(User user)
    {
        if (!await userManager.IsInRoleAsync(user, nameof(UserRole.User)))
            await userManager.AddToRoleAsync(user, nameof(UserRole.User));
    }

    private async Task EnsureUserProvisionedAsync(User user)
    {
        if (!await dbContext.Avatars.AnyAsync(a => a.UserId == user.Id))
            dbContext.Avatars.Add(new Avatar { UserId = user.Id });

        if (!await dbContext.Preferences.AnyAsync(p => p.UserId == user.Id))
        {
            dbContext.Add(new Preferences
            {
                UserId = user.Id,
                Notifications = new NotificationPreferences(),
            });
        }

        await userDefaultShopItemsService.GrantDefaultsAsync(user.Id);
    }
}
