using System.ComponentModel.DataAnnotations;

namespace Eduriam.Api.Areas.Cms.Models;

public class UpdateAtomModel
{
    [Required]
    [MaxLength(200)]
    public string ObjectiveName { get; set; } = default!;
}
