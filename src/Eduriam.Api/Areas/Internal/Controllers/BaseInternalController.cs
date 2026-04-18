using Eduriam.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Internal.Controllers;

[Area("Internal")]
[Route("api/internal/[controller]")]
[ApiController]
[Authorize(Policy = InternalAuthorizationPolicies.Internal)]
[ApiExplorerSettings(GroupName = "internal")]
public abstract class BaseInternalController : ControllerBase
{
}
