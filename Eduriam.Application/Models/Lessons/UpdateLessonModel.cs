using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Lessons;

public class UpdateLessonModel
{
    [Required]
    [MaxLength(Lesson.NameMaxLength)]
    public string Name { get; set; } = default!;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Url]
    public string? BackgroundImageUrl { get; set; }

    public int? Order { get; set; }
}
