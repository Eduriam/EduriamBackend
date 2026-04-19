using Eduriam.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Internal.Controllers;

[Area("Internal")]
[Route("api/internal/[controller]")]
[ApiController]
[Authorize(AuthenticationSchemes = ServiceCollectionExtensions.InternalApiAuthScheme)]
[ApiExplorerSettings(GroupName = "internal")]
public abstract class BaseInternalController : ControllerBase
{
}
