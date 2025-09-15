using Eduriam.Application.DTO.Auth;
using Eduriam.Application.DTO.Users;

namespace Eduriam.Application.Services.Contracts
{
    public interface IUserAuthService
    {
        Task<AuthUserRespDTO> RegisterUser(CreateUserDTO user);
        Task<AuthUserRespDTO> LoginUser(LoginUserDTO loginUserDTO);
        Task ResetPasswordToken(ResetPasswordDTO emailDTO);
        Task ChangePassword(ChangePasswordDTO resetPassword);
        Task ChangeEmail(ChangeEmailDTO changeEmailDTO);
        Task ChangeEmailConfirm(ChangeEmailConfirmDTO changeEmailConfirmDTO);
        Task<RefreshTokenRespDTO> RefreshToken(string refreshToken);

    }
}
