
using Eduriam.Application.Models.Base;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Models.Lessons;

public class LessonFilter : PaginationFilter
{
    public int? SectionId { get; set; }
}
