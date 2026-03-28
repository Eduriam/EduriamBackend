using Eduriam.Data.Filters;

namespace Eduriam.Application.Models.StudyBlocks;

public class StudyBlockFilter : PaginationFilter
{
    public int? AtomId { get; set; }
}
