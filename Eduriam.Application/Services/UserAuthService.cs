using AutoMapper;
using Eduriam.Application.Config;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Exceptions.Auth;
using Eduriam.Application.Helpers;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Entities;
using Eduriam.Data.Unit;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;


namespace Eduriam.Application.Services;

public class UserAuthService : IUserAuthService
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtService _jwtService;
    private readonly EmailService _emailHelper;
    private readonly SecuritySettings _configuration;

    public UserAuthService(IMapper mapper, IUnitOfWork unitOfWork, IJwtService jwtService, EmailService emailHelper, IOptions<SecuritySettings> configuration)
    {
        _mapper = mapper;
         _unitOfWork = unitOfWork;
        _jwtService = jwtService;
        _emailHelper = emailHelper;
        _configuration = configuration.Value;
    }

    public async Task<AuthUserRespModel> RegisterUser(CreateUserModel createUserModel)
    {
        var result = await _unitOfWork.UserManager.CreateAsync(new User() { UserName = createUserModel.Username, Email = createUserModel.Email }, createUserModel.Password);
        if (result.Succeeded)
        {
            var user = await _unitOfWork.UserManager.FindByNameAsync(createUserModel.Username);
            await _unitOfWork.UserManager.AddToRoleAsync(user, "USER");
            user.Name = GenerateRandomName();

            var roles = await _unitOfWork.UserManager.GetRolesAsync(user);
            var resp = new AuthUserRespModel();
            var userFull = await _unitOfWork.UserRepository.GetUserWithCourse(user.Id);
            var userModel = _mapper.Map<GetUserModel>(userFull);
            userModel.Role = roles.FirstOrDefault();
            resp.User = userModel;
            resp.IdToken = _jwtService.CreateAccessToken(user, roles);
            resp.RefreshToken = CreateAndSaveRefreshToken(user);

            _unitOfWork.SaveChanges();
            return resp;
        }
        else throw new SignupErrorException(result.Errors.First().Code);
    }

    public async Task<AuthUserRespModel> LoginUser(LoginUserModel loginUserModel)
    {
        var user = await _unitOfWork.UserManager.FindByEmailAsync(loginUserModel.Email);
        if (user != null)
        {
            if (await _unitOfWork.UserManager.CheckPasswordAsync(user, loginUserModel.Password))
            {
                var roles = await _unitOfWork.UserManager.GetRolesAsync(user);
                var resp = new AuthUserRespModel();
                var userFull = await _unitOfWork.UserRepository.GetUserWithCourse(user.Id);
                var userModel = _mapper.Map<GetUserModel>(userFull);
                userModel.Role = roles.FirstOrDefault();
                resp.User = userModel;
                resp.IdToken = _jwtService.CreateAccessToken(user, roles);
                resp.RefreshToken = CreateAndSaveRefreshToken(user);
                _unitOfWork.SaveChanges();
                return resp;
            }

        }
        throw new SignupErrorException("WRONG_EMAIL_OR_PASSWORD");
    }

    public async Task<RefreshTokenRespModel> RefreshToken(string refreshToken)
    {
        var tokenHash = HashToken(refreshToken);
        var user = await _unitOfWork.UserRepository.GetUserByRefreshTokenHash(tokenHash);
        if (user != null && user.RefreshTokenExpirationDate >= DateTime.Now)
        {
            var resp = new RefreshTokenRespModel();
            var roles = await _unitOfWork.UserManager.GetRolesAsync(user);
            resp.IdToken = _jwtService.CreateAccessToken(user, roles);
            resp.RefreshToken = CreateAndSaveRefreshToken(user);
            _unitOfWork.SaveChanges();
            return resp;
        }
        else throw new InvalidTokenException("Invalid refresh token.");

    }

    public async Task ResetPasswordToken(ResetPasswordModel emailModel)
    {
        var user = await _unitOfWork.UserManager.FindByEmailAsync(emailModel.Email);
        if (user != null)
        {
            var token = await _unitOfWork.UserManager.GeneratePasswordResetTokenAsync(user);
            _emailHelper.SendEmailPasswordReset(emailModel.Email, token);
        }
        else throw new SignupErrorException("WRONG_EMAIL");
    }

    public async Task ChangePassword(ChangePasswordModel resetPasswordModel)
    {
        var user = await _unitOfWork.UserManager.FindByEmailAsync(resetPasswordModel.Email);
        if (user != null)
        {
            var result = await _unitOfWork.UserManager.ResetPasswordAsync(user, resetPasswordModel.ResetToken, resetPasswordModel.Password);
            _unitOfWork.SaveChanges();
            if (!result.Succeeded)
                throw new SignupErrorException(result.Errors.First().Code);
        }
        else throw new SignupErrorException("WRONG_EMAIL");
    }



    public async Task ChangeEmail(ChangeEmailModel changeEmailModel)
    {
        var user = _unitOfWork.UserRepository.GetCurrentUser();
        var token = await _unitOfWork.UserManager.GenerateChangeEmailTokenAsync(user, changeEmailModel.NewEmail);
        _emailHelper.SendEmailChangeEmail(user.Email, changeEmailModel.NewEmail, token);
    }


    public async Task ChangeEmailConfirm(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        var user = await _unitOfWork.UserManager.FindByEmailAsync(changeEmailConfirmModel.OldEmail);
        if (user != null)
        {
            var result = await _unitOfWork.UserManager.ChangeEmailAsync(user, changeEmailConfirmModel.NewEmail, changeEmailConfirmModel.Token);
            _unitOfWork.SaveChanges();
            if (!result.Succeeded)
                throw new SignupErrorException(result.Errors.First().Code);
        }
        else throw new SignupErrorException("WRONG_EMAIL");
    }

    private string CreateAndSaveRefreshToken(User user)
    {
        var token = _jwtService.CreateRefreshToken();
        var tokenHash = HashToken(token);
        user.RefreshToken = tokenHash;
        user.RefreshTokenExpirationDate = DateTime.UtcNow.AddMinutes(_configuration.RefreshTokenExpirationMinutes);
        return token;
    }

    private string HashToken(string token)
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

