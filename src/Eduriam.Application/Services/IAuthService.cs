using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;

namespace Eduriam.Application.Services;

public interface IAuthService
{
    Task<AuthResponseModel> SignUpUserAsync(RegisterUserModel model);
    Task<AuthResponseModel> ConfirmRegistrationAsync(RegistrationConfirmModel model);
    Task<AuthResponseModel> SignInUserAsync(LoginUserModel model);
    Task ResetPasswordAsync(ResetPasswordModel model);
    Task ChangePasswordAsync(ChangePasswordModel model);
    Task ChangeEmailAsync(ChangeEmailModel model);
    Task ChangeEmailConfirmAsync(ChangeEmailConfirmModel model);
    Task<RefreshTokenRespModel> RefreshTokenAsync(string refreshToken);
    Task ResendEmailConfirmationAsync(ResendEmailConfirmationModel model);
}
