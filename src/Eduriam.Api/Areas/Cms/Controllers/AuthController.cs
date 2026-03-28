using Eduriam.Application.Models.Auth;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class AuthController(ICmsAuthService cmsAuthService) : BaseCmsApiController
{
    [AllowAnonymous]
    [HttpPost("token")]
    public async Task<IActionResult> GetToken([FromBody] ClientCredentialsAuthorizeModel credentials)
    {
        var token = await cmsAuthService.AuthenticateAsync(credentials.ClientId, credentials.ClientSecret);
        return Ok(new CmsTokenResponseModel { AccessToken = token });
    }
}
