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


namespace Eduriam.Application.Services;

public class UserAuthService : IUserAuthService
{
    private readonly IMapper _mapper;
    private readonly IUserRepository _userRepository;
    private readonly UserManager<User> _userManager;
    private readonly AppDbContenxt _dbContext;
    private readonly IJwtService _jwtService;
    private readonly EmailService _emailHelper;
    private readonly SecurityOptions _configuration;

    public UserAuthService(IMapper mapper, IUserRepository userRepository, UserManager<User> userManager, AppDbContenxt dbContext, IJwtService jwtService, EmailService emailHelper, IOptions<SecurityOptions> configuration)
    {
        _mapper = mapper;
        _userRepository = userRepository;
        _userManager = userManager;
        _dbContext = dbContext;
        _jwtService = jwtService;
        _emailHelper = emailHelper;
        _configuration = configuration.Value;
    }

    public async Task<AuthUserRespModel> RegisterUser(CreateUserModel createUserModel)
    {
        var result = await _userManager.CreateAsync(new User() { UserName = createUserModel.Username, Email = createUserModel.Email }, createUserModel.Password);
        if (result.Succeeded)
        {
            var user = await _userManager.FindByNameAsync(createUserModel.Username);
            await _userManager.AddToRoleAsync(user, "USER");
            user.Name = GenerateRandomName();

            var roles = await _userManager.GetRolesAsync(user);
            var resp = new AuthUserRespModel();
            var userFull = await _userRepository.GetUserWithCourse(user.Id);
            var userModel = _mapper.Map<GetUserModel>(userFull);
            userModel.Role = roles.FirstOrDefault();
            resp.User = userModel;
            resp.IdToken = _jwtService.CreateAccessToken(user, roles.ToList());
            resp.RefreshToken = CreateAndSaveRefreshToken(user);

            _dbContext.SaveChanges();
            return resp;
        }
        else throw new SignupErrorException(result.Errors.First().Code);
    }

    public async Task<AuthUserRespModel> LoginUser(LoginUserModel loginUserModel)
    {
        var user = await _userManager.FindByEmailAsync(loginUserModel.Email);
        if (user != null)
        {
            if (await _userManager.CheckPasswordAsync(user, loginUserModel.Password))
            {
                var roles = await _userManager.GetRolesAsync(user);
                var resp = new AuthUserRespModel();
                var userFull = await _userRepository.GetUserWithCourse(user.Id);
                var userModel = _mapper.Map<GetUserModel>(userFull);
                userModel.Role = roles.FirstOrDefault();
                resp.User = userModel;
                resp.IdToken = _jwtService.CreateAccessToken(user, roles.ToList());
                resp.RefreshToken = CreateAndSaveRefreshToken(user);
                _dbContext.SaveChanges();
                return resp;
            }

        }
        throw new SignupErrorException("WRONG_EMAIL_OR_PASSWORD");
    }

    public async Task<RefreshTokenRespModel> RefreshToken(string refreshToken)
    {
        var tokenHash = HashToken(refreshToken);
        var user = await _userRepository.GetUserByRefreshTokenHash(tokenHash);
        if (user != null && user.RefreshTokenExpirationDate >= DateTime.Now)
        {
            var resp = new RefreshTokenRespModel();
            var roles = await _userManager.GetRolesAsync(user);
            resp.IdToken = _jwtService.CreateAccessToken(user, roles.ToList());
            resp.RefreshToken = CreateAndSaveRefreshToken(user);
            _dbContext.SaveChanges();
            return resp;
        }
        else throw new InvalidTokenException("Invalid refresh token.");

    }

    public async Task ResetPasswordToken(ResetPasswordModel emailModel)
    {
        var user = await _userManager.FindByEmailAsync(emailModel.Email);
        if (user != null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            _emailHelper.SendEmailPasswordReset(emailModel.Email, token);
        }
        else throw new SignupErrorException("WRONG_EMAIL");
    }

    public async Task ChangePassword(ChangePasswordModel resetPasswordModel)
    {
        var user = await _userManager.FindByEmailAsync(resetPasswordModel.Email);
        if (user != null)
        {
            var result = await _userManager.ResetPasswordAsync(user, resetPasswordModel.ResetToken, resetPasswordModel.Password);
            _dbContext.SaveChanges();
            if (!result.Succeeded)
                throw new SignupErrorException(result.Errors.First().Code);
        }
        else throw new SignupErrorException("WRONG_EMAIL");
    }



    public async Task ChangeEmail(ChangeEmailModel changeEmailModel)
    {
        var user = _userRepository.GetCurrentUser();
        var token = await _userManager.GenerateChangeEmailTokenAsync(user, changeEmailModel.NewEmail);
        _emailHelper.SendEmailChangeEmail(user.Email, changeEmailModel.NewEmail, token);
    }


    public async Task ChangeEmailConfirm(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        var user = await _userManager.FindByEmailAsync(changeEmailConfirmModel.OldEmail);
        if (user != null)
        {
            var result = await _userManager.ChangeEmailAsync(user, changeEmailConfirmModel.NewEmail, changeEmailConfirmModel.Token);
            _dbContext.SaveChanges();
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

