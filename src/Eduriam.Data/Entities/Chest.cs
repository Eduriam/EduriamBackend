using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Chest : EntityBase
{
    public const int NameMaxLength = 100;

    public string Name { get; set; } = default!;
    public int MinValue { get; set; }
    public int MaxValue { get; set; }

    public virtual ICollection<UserChest> UserChests { get; set; } = [];
}

