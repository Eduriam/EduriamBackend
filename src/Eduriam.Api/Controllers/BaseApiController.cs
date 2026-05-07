using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[Route("api/[controller]")]
[Authorize(AuthenticationSchemes = Extensions.ServiceCollectionExtensions.ApiAuthScheme)]
public class BaseApiController : ApiControllerBase
{
}

