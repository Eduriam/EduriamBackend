using AutoMapper;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Exceptions.Auth;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Options;
using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Constants;

namespace Eduriam.Application.Services;

public class UserAuthService(IMapper mapper, IUserRepository userRepository, UserManager<User> userManager, AppDbContenxt dbContext,
    IJwtService jwtService, IEmailService emailService, IOptions<SecurityOptions> configuration) : IUserAuthService
{
    private readonly SecurityOptions _configuration = configuration.Value;

    public async Task RegisterUserAsync(CreateUserModel userModel)
    {
        var result = await userManager.CreateAsync(new User()
        {
            UserName = userModel.Username,
            Email = userModel.Email
        }, userModel.Password);

        if (!result.Succeeded)
            throw new SignupErrorException(result.Errors.First().Code);

        var user = await userManager.FindByNameAsync(userModel.Username);
        user!.Name = GenerateRandomName();

        await dbContext.SaveChangesAsync();

        var confirmationToken = await userManager.GenerateEmailConfirmationTokenAsync(user);

        await emailService.SendRegistrationEmailAsync(user.Email!, confirmationToken);
    }

    public async Task ConfirmRegistrationAsync(RegistrationConfirmModel registrationConfirmModel)
    {
        var user = await userManager.FindByEmailAsync(registrationConfirmModel.Email)
            ?? throw new SignupErrorException("WRONG_EMAIL");

        var result = await userManager.ConfirmEmailAsync(user, registrationConfirmModel.ConfirmationToken);

        if (!result.Succeeded)
            throw new SignupErrorException(result.Errors.First().Code);

        await userManager.AddToRoleAsync(user, RoleNames.User);
    }

    public async Task<AuthUserRespModel> LoginUserAsync(LoginUserModel loginUserModel)
    {
        var user = await userManager.FindByEmailAsync(loginUserModel.Email);
        if (user == null || !await userManager.CheckPasswordAsync(user, loginUserModel.Password))
            throw new SignupErrorException("WRONG_EMAIL_OR_PASSWORD");

        var roles = await userManager.GetRolesAsync(user);
        var resp = new AuthUserRespModel();
        var userFull = await userRepository.GetUserWithCourseAsync(user.Id);
        var userModel = mapper.Map<GetUserModel>(userFull);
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
        var user = await userRepository.GetUserByRefreshTokenHashAsync(tokenHash);

        if (user == null || !(user.RefreshTokenExpirationDate >= DateTime.Now))
            throw new InvalidTokenException("Invalid refresh token.");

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
            ?? throw new SignupErrorException("WRONG_EMAIL");

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        await emailService.SendEmailForgottenPasswordAsync(emailModel.Email, token);
    }

    public async Task ChangePasswordAsync(ChangePasswordModel resetPasswordModel)
    {
        var user = await userManager.FindByEmailAsync(resetPasswordModel.Email)
            ?? throw new SignupErrorException("WRONG_EMAIL");

        var result = await userManager.ResetPasswordAsync(user, resetPasswordModel.ResetToken, resetPasswordModel.Password);
        await dbContext.SaveChangesAsync();

        if (!result.Succeeded)
            throw new SignupErrorException(result.Errors.First().Code);
    }

    public async Task ChangeEmailAsync(ChangeEmailModel changeEmailModel)
    {
        var user = userRepository.GetCurrentUser();
        var token = await userManager.GenerateChangeEmailTokenAsync(user, changeEmailModel.NewEmail);
        await emailService.SendEmailChangeEmailAsync(user.Email!, changeEmailModel.NewEmail, token);
    }

    public async Task ChangeEmailConfirmAsync(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        var user = await userManager.FindByEmailAsync(changeEmailConfirmModel.OldEmail)
            ?? throw new SignupErrorException("WRONG_EMAIL");

        var result = await userManager.ChangeEmailAsync(user, changeEmailConfirmModel.NewEmail, changeEmailConfirmModel.Token);
        await dbContext.SaveChangesAsync();

        if (!result.Succeeded)
            throw new SignupErrorException(result.Errors.First().Code);
    }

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

    private static string GenerateRandomName()
    {
        const int nameLength = 10;
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        var random = new Random();
        var stringChars = new char[nameLength];

        for (var i = 0; i < stringChars.Length; i++)
        {
            stringChars[i] = chars[random.Next(chars.Length)];
        }

        return new string(stringChars);
    }
}
