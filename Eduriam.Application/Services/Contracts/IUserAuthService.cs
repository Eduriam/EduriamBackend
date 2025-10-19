using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;

namespace Eduriam.Application.Services.Contracts;

public interface IUserAuthService
{
    Task RegisterUserAsync(CreateUserModel userModel);
    Task ConfirmRegistrationAsync(RegistrationConfirmModel registrationConfirmModel);
    Task<AuthUserRespModel> LoginUserAsync(LoginUserModel loginUserModel);
    Task SendForgottenPasswordAsync(ResetPasswordModel emailModel);
    Task ChangePasswordAsync(ChangePasswordModel resetPasswordModel);
    Task ChangeEmailAsync(ChangeEmailModel changeEmailModel);
    Task ChangeEmailConfirmAsync(ChangeEmailConfirmModel changeEmailConfirmModel);
    Task<RefreshTokenRespModel> RefreshTokenAsync(string refreshToken);
}
