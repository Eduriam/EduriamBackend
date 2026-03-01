using Eduriam.Application.Models.Base;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Models.Chapters;

public class ChapterFilter : PaginationFilter
{
    public int? CourseId { get; set; }
}
