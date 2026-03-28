using Eduriam.Data.Filters;

namespace Eduriam.Application.Models.Sections;

public class SectionFilter : PaginationFilter
{
    public int? ChapterId { get; set; }
}
