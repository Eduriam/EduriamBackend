using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Chapters;

public class ChapterUpdateModel
{
    [Required]
    [MaxLength(Chapter.NameMaxLength)]
    public string Name { get; set; } = default!;

    [Required]
    public int? Order { get; set; }
}
