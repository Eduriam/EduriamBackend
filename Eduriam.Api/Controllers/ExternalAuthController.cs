using Eduriam.Application.Models.Auth;
using Eduriam.Application.Options;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Eduriam.Api.Controllers;

public class ExternalAuthController(IGoogleAuthService googleAuthService, IOptions<FrontendOptions> frontendOptions)
    : BaseApiController
{
    [AllowAnonymous]
    [HttpGet("google/authorize")]
    public async Task<IActionResult> GetGoogleAuthorizationUrl()
    {
        var result = await googleAuthService.GetAuthorizationUrlAsync();
        return Single(result);
    }

    [AllowAnonymous]
    [HttpGet("google/callback")]
    public async Task<IActionResult> GoogleCallback(
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error)
    {
        var frontend = frontendOptions.Value;

        if (!string.IsNullOrEmpty(error))
        {
            var errorUri = new UriBuilder(frontend.BaseUrl)
            {
                Path = frontend.LoginCallbackPath,
                Fragment = $"error={Uri.EscapeDataString(error)}"
            };
            return Redirect(errorUri.ToString());
        }

        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state))
            return BadRequest();

        var authCode = await googleAuthService.HandleCallbackAsync(code, state);

        var uri = new UriBuilder(frontend.BaseUrl)
        {
            Path = frontend.LoginCallbackPath,
            Query = $"code={Uri.EscapeDataString(authCode)}"
        };

        return Redirect(uri.ToString());
    }

    [AllowAnonymous]
    [HttpPost("/authorize")]
    public async Task<IActionResult> ExchangeGoogleAuthCode(AuthCodeExchangeModel model)
    {
        var result = await googleAuthService.ExchangeAuthCodeAsync(model.Code);
        return Single(result);
    }
}
