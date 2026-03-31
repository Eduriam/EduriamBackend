using System.Text.Json.Serialization;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudySessions;

public class StudySessionCreateModel
{
    public int? LessonId { get; set; }
    public int? CourseId { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter<StudyBlockMode>))]
    public StudyBlockMode? Mode { get; set; }
}
