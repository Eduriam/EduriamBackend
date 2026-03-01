using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Extensions;

public static class QueryablePaginationExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> source,
        PaginationFilter filter,
        CancellationToken cancellationToken = default)
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        if (filter is null)
            throw new ArgumentNullException(nameof(filter));

        var page = filter.Page <= 0 ? PaginationFilter.DefaultPage : filter.Page;
        var pageSize = filter.PageSize <= 0 ? PaginationFilter.DefaultPageSize : filter.PageSize;

        var totalItems = await source.CountAsync(cancellationToken);

        if (totalItems == 0)
        {
            return new PagedResult<T>(Array.Empty<T>(), 0, page, pageSize);
        }

        var skip = (page - 1) * pageSize;

        var items = await source
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<T>(items, totalItems, page, pageSize);
    }
}

