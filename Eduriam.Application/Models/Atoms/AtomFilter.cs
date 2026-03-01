using Eduriam.Application.Models.Base;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Models.Atoms;

public class AtomFilter : PaginationFilter
{
    public int? LessonId { get; set; }
}
