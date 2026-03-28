using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Courses;

public class CourseCreateModel
{
    [Required]
    [MaxLength(Course.NameMaxLength)]
    public string Name { get; set; } = default!;

    [Required]
    [MaxLength(Course.DescriptionMaxLength)]
    public string Description { get; set; } = default!;

    [Url]
    public string? ThumbnailUrl { get; set; }

    public List<CourseTagInputModel>? Tags { get; set; }
}
