using Eduriam.Application.Models.Base;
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
    protected IActionResult Single<T>(T value, string? message = null, object? meta = null)
    {
        var response = new ApiResponse<T>
        {
            Data = value,
            Success = true,
            Message = message,
            Meta = meta
        };

        return Ok(response);
    }

    protected IActionResult CreatedSingleAtAction<T>(string actionName, object routeValues, T value, string? message = null,
        object? meta = null)
    {
        var response = new ApiResponse<T>
        {
            Data = value,
            Success = true,
            Message = message,
            Meta = meta
        };

        return CreatedAtAction(actionName, routeValues, response);
    }

    protected IActionResult Collection<T>(
        IEnumerable<T> items,
        object? meta = null,
        string? message = null)
    {
        var list = items is IReadOnlyList<T> readOnlyList ? readOnlyList : items.ToList();

        var response = new ApiResponse<IReadOnlyList<T>>
        {
            Data = list,
            Success = true,
            Message = message,
            Meta = meta
        };

        return Ok(response);
    }

    protected IActionResult Collection<T>(
        PagedResult<T> pagedResult,
        string? message = null)
    {
        var meta = new PaginationMeta
        {
            Page = pagedResult.Page,
            PageSize = pagedResult.PageSize,
            TotalItems = pagedResult.TotalItems,
            TotalPages = pagedResult.TotalPages,
            HasNext = pagedResult.HasNext,
            HasPrevious = pagedResult.HasPrevious
        };

        var response = new ApiResponse<IReadOnlyList<T>>
        {
            Data = pagedResult.Items,
            Success = true,
            Message = message,
            Meta = meta
        };

        return Ok(response);
    }
}

