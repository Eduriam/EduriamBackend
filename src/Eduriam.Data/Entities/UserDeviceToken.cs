using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class UserDeviceToken : EntityBase
{
    public const int TokenMaxLength = 1024;

    public int UserId { get; set; }
    public string Token { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
    public DateTime LastSeenAt { get; set; }
    public virtual User User { get; set; } = default!;
}
