using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Options;
using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Constants;
using Eduriam.Application.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserAuthService(UserMapper userMapper, AppDbContext dbContext, ICurrentUserContext userContext,
    UserManager<User> userManager, IJwtService jwtService, IEmailService emailService,
    IOptions<SecurityOptions> configuration) : IUserAuthService
{
    private readonly SecurityOptions _configuration = configuration.Value;

    public async Task RegisterUserAsync(CreateUserModel userModel)
    {
        var result = await userManager.CreateAsync(new User()
        {
            UserName = userModel.Username,
            Email = userModel.Email,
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

    public async Task<AuthUserRespModel> LoginUserAsync(LoginUserModel loginUserModel)
    {
        var user = await userManager.FindByEmailAsync(loginUserModel.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, loginUserModel.Password))
            throw new HandledException("WRONG_EMAIL_OR_PASSWORD");

        var roles = await userManager.GetRolesAsync(user);
        var resp = new AuthUserRespModel();
        var userFull = await dbContext.Users
            .FirstOrDefaultAsync(e => e.Id == user.Id);
        var userModel = userMapper.ToGetUserModel(userFull!);
        userModel.Role = roles.FirstOrDefault();
        resp.User = userModel;
        resp.IdToken = jwtService.CreateAccessToken(user, roles.ToList());
        resp.RefreshToken = CreateAndSaveRefreshToken(user);
        await dbContext.SaveChangesAsync();

        return resp;
    }

    public async Task<RefreshTokenRespModel> RefreshTokenAsync(string refreshToken)
    {
        var tokenHash = HashToken(refreshToken);
        var user = await dbContext.Users
            .FirstOrDefaultAsync(e => e.RefreshToken == tokenHash);

        if (user is null || user.RefreshTokenExpirationDate < DateTime.UtcNow)
            throw new UnauthorizedException("Invalid refresh token.");

        var resp = new RefreshTokenRespModel();
        var roles = await userManager.GetRolesAsync(user);
        resp.IdToken = jwtService.CreateAccessToken(user, roles.ToList());
        resp.RefreshToken = CreateAndSaveRefreshToken(user);
        await dbContext.SaveChangesAsync();

        return resp;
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

    private string CreateAndSaveRefreshToken(User user)
    {
        var token = jwtService.CreateRefreshToken();
        var tokenHash = HashToken(token);
        user.RefreshToken = tokenHash;
        user.RefreshTokenExpirationDate = DateTime.UtcNow.AddMinutes(_configuration.RefreshTokenExpirationMinutes);
        return token;
    }

    private static string HashToken(string token)
    {
        var inputBytes = Encoding.UTF8.GetBytes(token);
        var inputHash = SHA256.HashData(inputBytes);
        return Convert.ToHexString(inputHash);
    }
}
