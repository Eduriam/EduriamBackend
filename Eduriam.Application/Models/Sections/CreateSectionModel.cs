using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Sections;

public class CreateSectionModel
{
    [Required]
    public int? ChapterId { get; set; }

    [Required]
    [MaxLength(Section.NameMaxLength)]
    public string Name { get; set; } = default!;

    [Required]
    public int? Order { get; set; }
}
