using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class UserToken : EntityBase
{
    public int UserId { get; set; }
    public string RefreshToken { get; set; } = default!;
    public Guid FamilyId { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime ExpirationDate { get; set; }
    public virtual User User { get; set; } = default!;
}
