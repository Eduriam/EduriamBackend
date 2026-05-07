using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class TournamentGroup : EntityBase
{
    public int LeagueTournamentId { get; set; }
    public virtual LeagueTournament LeagueTournament { get; set; } = default!;
    public LeagueType Tier { get; set; }
    public int GroupIndex { get; set; }

    public virtual ICollection<TournamentGroupUser> Users { get; set; } = [];
}
