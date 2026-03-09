using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.StudySessions;

public class AtomProgressCreateModel
{
    [Required]
    public int? AtomId { get; set; }

    [Required]
    [Range(0, 100)]
    public int? Rating { get; set; }
}
