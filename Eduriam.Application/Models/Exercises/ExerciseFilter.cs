using Eduriam.Application.Models.Base;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Models.Exercises;

public class ExerciseFilter : PaginationFilter
{
    public int? AtomId { get; set; }
}
