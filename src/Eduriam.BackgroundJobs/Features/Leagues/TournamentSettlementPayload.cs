namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentSettlementPayload
{
    public List<LeagueChangeItemDto> LeagueChanges { get; init; } = [];
    public List<FirstPlaceItemDto> FirstPlaces { get; init; } = [];

    public bool HasAny => LeagueChanges.Count > 0 || FirstPlaces.Count > 0;
}

internal sealed class LeagueChangeItemDto
{
    public int UserId { get; init; }
    public int TargetLeague { get; init; }
    public bool Promoted { get; init; }
}

internal sealed class FirstPlaceItemDto
{
    public int UserId { get; init; }
    public int LeagueDuringTournament { get; init; }
}
