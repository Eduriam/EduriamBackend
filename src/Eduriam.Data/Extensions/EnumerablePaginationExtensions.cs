using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Data.Extensions;

public static class EnumerablePaginationExtensions
{
    public static PagedResult<T> ToPagedResult<T>(this IEnumerable<T> source, PaginationFilter filter)
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        if (filter is null)
            throw new ArgumentNullException(nameof(filter));

        var page = filter.Page <= 0 ? PaginationFilter.DefaultPage : filter.Page;
        var pageSize = filter.PageSize <= 0 ? PaginationFilter.DefaultPageSize : filter.PageSize;

        var list = source as IList<T> ?? source.ToList();
        var totalItems = list.Count;

        if (totalItems == 0)
            return new PagedResult<T>(Array.Empty<T>(), 0, page, pageSize);

        var skip = (page - 1) * pageSize;

        var items = list.Skip(skip).Take(pageSize).ToList();
        return new PagedResult<T>(items, totalItems, page, pageSize);
    }
}
