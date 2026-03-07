using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Atoms;

public class AtomCreateModel
{
    [Required]
    [MaxLength(200)]
    public string ObjectiveName { get; set; } = default!;
}
