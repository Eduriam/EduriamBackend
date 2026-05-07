namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentSlotSettings
{
    public int DefaultPromotionSlots { get; init; }
    public int DefaultDemotionSlots { get; init; }
    public int BottomLeaguePromotionSlots { get; init; }
    public int BottomLeagueDemotionSlots { get; init; }
    public int TopLeaguePromotionSlots { get; init; }
    public int TopLeagueDemotionSlots { get; init; }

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
