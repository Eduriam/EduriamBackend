using Eduriam.Api.Controllers;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Internal.Controllers;

[Area("Internal")]
[Route("api/internal/[controller]")]
[ApiExplorerSettings(GroupName = "internal")]
public sealed class AuthController(IInternalAuthService internalAuthService) : ApiControllerBase
{
    [AllowAnonymous]
    [HttpPost("token")]
    public async Task<ActionResult<CmsTokenResponseModel>> GetToken([FromBody] ClientCredentialsAuthorizeModel credentials)
    {
        var token = await internalAuthService.AuthenticateAsync(credentials.ClientId, credentials.ClientSecret);
        return Single(new CmsTokenResponseModel { AccessToken = token });
    }
}
