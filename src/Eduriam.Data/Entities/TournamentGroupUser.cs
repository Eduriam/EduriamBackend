using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class TournamentGroupUser : EntityBase
{
    public int LeagueTournamentId { get; set; }
    public virtual LeagueTournament LeagueTournament { get; set; } = default!;
    public int TournamentGroupId { get; set; }
    public virtual TournamentGroup TournamentGroup { get; set; } = default!;
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;
    public DateTime JoinedAtUtc { get; set; }
    public int Score { get; set; }
    public int? ResultRank { get; set; }
    public DateTime? DemotionRiskNotificationSentAt { get; set; }
}
