using System.Text.Json;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudySessions;

public class StudySessionBlockModel
{
    public int Id { get; set; }
    public StudyBlockType Type { get; set; }
    public StudyBlockMode Mode { get; set; }

    public JsonDocument Content { get; set; } = default!;
    public int AtomId { get; set; }
}
