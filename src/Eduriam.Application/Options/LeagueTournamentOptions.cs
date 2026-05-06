using Eduriam.Data.Enums;

namespace Eduriam.Application.Options;

public sealed class LeagueTournamentOptions
{
    public const string SectionName = "LeagueTournament";

    public int MaxPlayersPerGroup { get; init; } = 20;
    public int ActiveWeekDurationHours { get; init; } = 164;
    public int SessionCompletionMatchGapMinutes { get; init; } = 1440;
    public int DefaultPromotionSlots { get; init; } = 5;
    public int DefaultDemotionSlots { get; init; } = 5;
    public int BottomLeaguePromotionSlots { get; init; } = 10;
    public int BottomLeagueDemotionSlots { get; init; } = 0;
    public int TopLeaguePromotionSlots { get; init; } = 0;
    public int TopLeagueDemotionSlots { get; init; } = 10;

    public int GetPromotionSlots(LeagueType league)
        => league == LeagueType.Iron
            ? BottomLeaguePromotionSlots
            : league == LeagueType.Mythic
                ? TopLeaguePromotionSlots
                : DefaultPromotionSlots;

    public int GetDemotionSlots(LeagueType league)
        => league == LeagueType.Iron
            ? BottomLeagueDemotionSlots
            : league == LeagueType.Mythic
                ? TopLeagueDemotionSlots
                : DefaultDemotionSlots;
}
