using System.ComponentModel.DataAnnotations;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Sections;

public class UpdateSectionModel
{
    [Required]
    [MaxLength(Section.NameMaxLength)]
    public string Name { get; set; } = default!;

    [Required]
    public int? Order { get; set; }
}
