using System.ComponentModel.DataAnnotations.Schema;

namespace Eduriam.Data.Entities;

public class WordExample : EntityBase
{
    public string TextL1 { get; set; } = default!;
    public string TextL2 { get; set; } = default!;
    public string? AudioUrl { get; set; }
    public int? WordId { get; set; }
    public virtual Word? Word { get; set; }
}
