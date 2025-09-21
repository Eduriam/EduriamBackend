using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;

namespace Eduriam.Application.Services.Contracts;

public interface IUserAuthService
{
    Task<AuthUserRespModel> RegisterUser(CreateUserModel user);
    Task<AuthUserRespModel> LoginUser(LoginUserModel loginUserModel);
    Task ResetPasswordToken(ResetPasswordModel emailModel);
    Task ChangePassword(ChangePasswordModel resetPassword);
    Task ChangeEmail(ChangeEmailModel changeEmailModel);
    Task ChangeEmailConfirm(ChangeEmailConfirmModel changeEmailConfirmModel);
    Task<RefreshTokenRespModel> RefreshToken(string refreshToken);
}
