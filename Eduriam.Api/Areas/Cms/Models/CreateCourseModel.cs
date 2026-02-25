using System.ComponentModel.DataAnnotations;

namespace Eduriam.Api.Areas.Cms.Models;

public class CreateCourseModel
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = default!;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = default!;

    [Url]
    public string? ThumbnailUrl { get; set; }
}
