namespace Eduriam.Data.Entities;

public class UserToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string RefreshToken { get; set; } = default!;
    public DateTime ExpirationDate { get; set; }
    public virtual User User { get; set; } = default!;
}
