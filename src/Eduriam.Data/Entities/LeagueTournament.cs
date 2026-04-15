using Eduriam.Data.Entities.Base;
namespace Eduriam.Data.Entities;

public class LeagueTournament : EntityBase
{
    public DateTime CreatedAtUtc { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime? EndsAtUtc { get; set; }

    public virtual ICollection<TournamentGroup> Groups { get; set; } = [];
}
