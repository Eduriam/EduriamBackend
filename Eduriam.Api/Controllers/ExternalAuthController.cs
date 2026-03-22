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
    
}
