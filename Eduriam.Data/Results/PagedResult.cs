using System;
using System.Collections.Generic;

namespace Eduriam.Data.Results;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; }

    public int TotalItems { get; }

    public int Page { get; }

    public int PageSize { get; }

    public int TotalPages => PageSize == 0
        ? 0
        : (int)Math.Ceiling((double)TotalItems / PageSize);

    public bool HasNext => Page < TotalPages;

    public bool HasPrevious => Page > 1;

    public PagedResult(IReadOnlyList<T> items, int totalItems, int page, int pageSize)
    {
        Items = items;
        TotalItems = totalItems;
        Page = page;
        PageSize = pageSize;
    }
}

