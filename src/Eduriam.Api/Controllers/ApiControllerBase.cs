using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[ApiController]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status204NoContent)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
public abstract class ApiControllerBase : ControllerBase
{
    protected ActionResult<T> Single<T>(T value) => Ok(value);

    protected ActionResult<T> CreatedSingleAtAction<T>(string actionName, object routeValues, T value)
        => CreatedAtAction(actionName, routeValues, value);

    protected ActionResult<IReadOnlyList<T>> Collection<T>(IEnumerable<T> items) => Ok(items);

    protected ActionResult<PagedResult<T>> Collection<T>(PagedResult<T> pagedResult) => Ok(pagedResult);
}
