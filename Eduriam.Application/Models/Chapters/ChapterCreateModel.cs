using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Chapters;

public class ChapterCreateModel
{
    [Required]
    public int? CourseId { get; set; }

    [Required]
    [MaxLength(Chapter.NameMaxLength)]
    public string Name { get; set; } = default!;

    [Required]
    public int? Order { get; set; }
}
