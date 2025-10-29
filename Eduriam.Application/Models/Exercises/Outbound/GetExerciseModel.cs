using System.Text.Json.Serialization;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetExerciseModel
{
    public int Id { get; set; }
    public string Type { get; set; } = default!;
    public int LessonItemId { get; set; }
    public bool IsNew { get; set; } = false;
    public int? LessonId { get; set; }
}