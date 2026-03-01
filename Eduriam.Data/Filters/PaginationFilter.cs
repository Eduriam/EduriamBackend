namespace Eduriam.Data.Filters;

public class PaginationFilter
{
    public const int MinPage = 1;
    public const int MinPageSize = 1;
    public const int MaxPageSize = 100;
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 10;

    private int _page = DefaultPage;
    private int _pageSize = DefaultPageSize;

    public int Page
    {
        get => _page;
        set => _page = value < MinPage ? MinPage : value;
    }

    public int PageSize
    {
        get => _pageSize;
        set
        {
            var size = value;

            if (size < MinPageSize)
            {
                size = MinPageSize;
            }
            else if (size > MaxPageSize)
            {
                size = MaxPageSize;
            }

            _pageSize = size;
        }
    }
}


