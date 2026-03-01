using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class BaseApiController : ApiControllerBase
{
}

