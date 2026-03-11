using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Constants;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserAuthService(AppDbContext dbContext, ICurrentUserContext userContext,
    UserManager<User> userManager, ITokenService tokenService, IEmailService emailService) : IUserAuthService
{

    public async Task SignUpUserAsync(RegisterUserModel userModel)
    {
        var result = await userManager.CreateAsync(new User()
        {
            UserName = userModel.UserName,
            Email = userModel.Email,
            FirstName = userModel.FirstName,
            LastName = userModel.LastName,
            Identifier = UserIdentifierService.GenerateRandomIdentifier()
        }, userModel.Password);

        if (!result.Succeeded)
            throw new HandledException(MapIdentityErrorCode(result.Errors.First().Code));

        var user = await userManager.FindByEmailAsync(userModel.Email);

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user!);

        await emailService.SendRegistrationEmailAsync(user!.Email!, confirmationToken);
    }

    public async Task ConfirmRegistrationAsync(RegistrationConfirmModel registrationConfirmModel)
    {
        var user = await userManager.FindByEmailAsync(registrationConfirmModel.Email)
            ?? throw new HandledException("WRONG_EMAIL");

        var result = await userManager.ConfirmEmailAsync(user, registrationConfirmModel.ConfirmationToken);

        if (!result.Succeeded)
            throw new HandledException(MapIdentityErrorCode(result.Errors.First().Code));

        await userManager.AddToRoleAsync(user, RoleNames.User);
    }

    public async Task<AuthUserResponseModel> SignInUserAsync(LoginUserModel loginUserModel)
    {
        var user = await userManager.FindByEmailAsync(loginUserModel.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, loginUserModel.Password))
            throw new HandledException("WRONG_EMAIL_OR_PASSWORD");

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
            throw new UnauthorizedException("Invalid refresh token.");

        dbContext.UserRefreshTokens.Remove(userToken);

        var authResp = await tokenService.BuildAuthResponseAsync(userToken.User);
        await dbContext.SaveChangesAsync();

        return new RefreshTokenRespModel
        {
            IdToken = authResp.AccessToken,
            RefreshToken = authResp.RefreshToken
        };
    }

    public async Task SendForgottenPasswordAsync(ResetPasswordModel emailModel)
    {
        var user = await userManager.FindByEmailAsync(emailModel.Email)
            ?? throw new HandledException("WRONG_EMAIL");

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        await emailService.SendEmailForgottenPasswordAsync(emailModel.Email, token);
    }

    public async Task ChangePasswordAsync(ChangePasswordModel resetPasswordModel)
    {
        var user = await userManager.FindByEmailAsync(resetPasswordModel.Email)
            ?? throw new HandledException("WRONG_EMAIL");

        var result = await userManager.ResetPasswordAsync(user, resetPasswordModel.ResetToken, resetPasswordModel.Password);

        if (!result.Succeeded)
            throw new HandledException(MapIdentityErrorCode(result.Errors.First().Code));
    }

    public async Task ChangeEmailAsync(ChangeEmailModel changeEmailModel)
    {
        var user = await dbContext.Users.FirstAsync(u => u.Id == userContext.UserId);
        var token = await userManager.GenerateChangeEmailTokenAsync(user, changeEmailModel.NewEmail);
        await emailService.SendEmailChangeEmailAsync(user.Email!, changeEmailModel.NewEmail, token);
    }

    public async Task ChangeEmailConfirmAsync(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        var user = await userManager.FindByEmailAsync(changeEmailConfirmModel.OldEmail)
            ?? throw new HandledException("WRONG_EMAIL");

        var result = await userManager.ChangeEmailAsync(user, changeEmailConfirmModel.NewEmail, changeEmailConfirmModel.Token);
        await dbContext.SaveChangesAsync();

        if (!result.Succeeded)
            throw new HandledException(MapIdentityErrorCode(result.Errors.First().Code));
    }

    private static string MapIdentityErrorCode(string code)
        => code switch
        {
            "DuplicateUserName" => "USERNAME_TAKEN",
            "DuplicateEmail" => "EMAIL_ADDRESS_TAKEN",
            "PasswordTooShort" => "PASSWORD_TOO_SHORT",
            "InvalidEmail" => "INVALID_EMAIL_ADDRESS",
            "InvalidUserName" => "INVALID_USERNAME",
            _ => code,
        };

    }
