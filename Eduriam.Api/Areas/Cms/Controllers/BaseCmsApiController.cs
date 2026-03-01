using Eduriam.Api.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

[Route("cms-api/[controller]")]
[Authorize(AuthenticationSchemes = "CmsBearer")]
[ApiExplorerSettings(GroupName = "cms")]
public class BaseCmsApiController : ApiControllerBase
{
}

