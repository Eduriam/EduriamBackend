using System.ComponentModel.DataAnnotations;

namespace Eduriam.Api.Areas.Cms.Models;

public class CreateLessonModel
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = default!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Url]
    public string? BackgroundImageUrl { get; set; }

    [MaxLength(100)]
    public string? Icon { get; set; }

    public int? Order { get; set; }
}
