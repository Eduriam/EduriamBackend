using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Lessons;

public class CreateLessonModel
{
    [Required]
    public int? SectionId { get; set; }

    [Required]
    [MaxLength(Lesson.NameMaxLength)]
    public string Name { get; set; } = default!;

    [MaxLength(Lesson.DescriptionMaxLength)]
    public string? Description { get; set; }

    [Url]
    public string? BackgroundImageUrl { get; set; }

    public int? Order { get; set; }
}
