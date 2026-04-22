using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class UserNotice : EntityBase
{
    public const int TypeMaxLength = 64;

    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public NoticeType Type { get; set; }
    public string PayloadJson { get; set; } = "{}";
    public DateTime CreatedAt { get; set; }
    public DateTime ActiveFrom { get; set; }
}
