using Eduriam.Application.Energy;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class AuthService(AppDbContext dbContext, ICurrentUserContext userContext,
    UserManager<User> userManager, ITokenService tokenService, IEmailService emailService) : IAuthService
{

    public async Task<AuthResponseModel> SignUpUserAsync(RegisterUserModel model)
    {
        var result = await userManager.CreateAsync(new User()
        {
            UserName = model.UserName,
            Email = model.Email,
            Name = model.UserName,
            Energy = UserEnergyPolicy.NormalMaxEnergy,
            EnergyResetAt = DateTime.UtcNow,
        }, model.Password);

        if (!result.Succeeded)
            throw new HandledException(MapIdentityErrorCode(result.Errors.First().Code));

        var user = await userManager.FindByEmailAsync(model.Email)
            ?? throw new HandledException(ErrorCodes.Auth.UserNotFound);

        await userManager.AddToRoleAsync(user, nameof(UserRole.User));

        dbContext.Avatars.Add(new Avatar { UserId = user.Id });

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        await emailService.SendRegistrationEmailAsync(user.Id, user.Email!, confirmationToken);

        var resp = await tokenService.BuildAuthResponseAsync(user);
        await dbContext.SaveChangesAsync();
        return resp;
    }

    public async Task<AuthResponseModel> ConfirmRegistrationAsync(RegistrationConfirmModel model)
    {
        var user = await userManager.FindByIdAsync(model.UserId.ToString())
            ?? throw new HandledException(ErrorCodes.Auth.UserNotFound);

        var result = await userManager.ConfirmEmailAsync(user, model.ConfirmationToken);

        if (!result.Succeeded)
            throw new HandledException(ErrorCodes.Auth.EmailConfirmationTokenExpired);

        if (!await userManager.IsInRoleAsync(user, nameof(UserRole.User)))
            await userManager.AddToRoleAsync(user, nameof(UserRole.User));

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
        var user = await userManager.FindByEmailAsync(model.Email)
            ?? throw new HandledException(ErrorCodes.Auth.WrongEmail);

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        await emailService.SendEmailForgottenPasswordAsync(user.Id, model.Email, token);
    }

    public async Task ChangePasswordAsync(ChangePasswordModel model)
    {
        var user = await userManager.FindByIdAsync(model.UserId.ToString())
            ?? throw new HandledException(ErrorCodes.Auth.UserNotFound);

        var result = await userManager.ResetPasswordAsync(user, model.ResetToken, model.Password);

        if (!result.Succeeded)
            throw new HandledException(MapIdentityErrorCode(result.Errors.First().Code));
    }

    public async Task ChangeEmailAsync(ChangeEmailModel model)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userContext.UserId)
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);
        var token = await userManager.GenerateChangeEmailTokenAsync(user, model.NewEmail);
        await emailService.SendEmailChangeEmailAsync(user.Id, model.NewEmail, token);
    }

    public async Task ResendEmailConfirmationAsync(ResendEmailConfirmationModel model)
    {
        var user = await userManager.FindByIdAsync(model.UserId.ToString())
            ?? throw new HandledException(ErrorCodes.Auth.UserNotFound);

        if (user.EmailConfirmed)
            return;

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);
        await emailService.SendRegistrationEmailAsync(user.Id, user.Email!, confirmationToken);
    }

    public async Task ChangeEmailConfirmAsync(ChangeEmailConfirmModel model)
    {
        var user = await userManager.FindByIdAsync(model.UserId.ToString())
            ?? throw new HandledException(ErrorCodes.Auth.UserNotFound);

        var result = await userManager.ChangeEmailAsync(user, model.NewEmail, model.Token);

        if (!result.Succeeded)
            throw new HandledException(MapIdentityErrorCode(result.Errors.First().Code));
    }

    private static string MapIdentityErrorCode(string code)
        => code switch
        {
            "DuplicateUserName" => ErrorCodes.Auth.UserNameTaken,
            "DuplicateEmail" => ErrorCodes.Auth.EmailAddressTaken,
            "PasswordTooShort" => ErrorCodes.Auth.PasswordTooShort,
            "InvalidEmail" => ErrorCodes.Auth.InvalidEmailAddress,
            "InvalidUserName" => ErrorCodes.Auth.InvalidUserName,
            _ => code,
        };

    }
