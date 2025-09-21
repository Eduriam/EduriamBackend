namespace Eduriam.Data.Entities;

public class LearningStat : EntityBase
{
    public DateTime Date { get; set; }
    public int Points { get; set; }
    public string? UserId { get; set; }
    public virtual User? User { get; set; }
}
