using System.Text.Json;
using System.Text.Json.Serialization;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudySessions;

public class StudySessionBlockModel
{
    public int Id { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter<StudyBlockType>))]
    public StudyBlockType Type { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter<StudyBlockMode>))]
    public StudyBlockMode Mode { get; set; }

    public JsonDocument Content { get; set; } = default!;
    public int AtomId { get; set; }
}
