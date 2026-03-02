using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Atoms;

public class AtomUpdateModel
{
    [Required]
    [MaxLength(200)]
    public string ObjectiveName { get; set; } = default!;

    [Required]
    public int? Order { get; set; }
}
