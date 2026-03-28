using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudySessions;

public class StudySessionCreateModel : IValidatableObject
{
    public int? LessonId { get; set; }
    public int? CourseId { get; set; }

    [Required]
    [JsonConverter(typeof(JsonStringEnumConverter<StudyBlockMode>))]
    public StudyBlockMode? Mode { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (LessonId is null && CourseId is null)
            yield return new ValidationResult(
                "At least one of LessonId or CourseId must be provided.",
                [nameof(LessonId), nameof(CourseId)]);
    }
}
