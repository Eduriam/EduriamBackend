using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.StudyBlocks;

public class StudyBlockUpdateModel
{
    [Required]
    public StudyBlockType? Type { get; set; }

    [Required]
    public StudyBlockMode? Mode { get; set; }

    public int? Order { get; set; }

    [Required]
    public JsonDocument Content { get; set; } = default!;

    [Required]
    public int? AtomId { get; set; }
}
