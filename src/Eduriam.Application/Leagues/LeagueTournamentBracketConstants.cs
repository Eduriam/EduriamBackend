namespace Eduriam.Application.Leagues;

public static class LeagueTournamentBracketConstants
{
    public const int PromotionSlots = 5;
    public const int DemotionSlots = 5;

    public static readonly TimeSpan ActiveWeekDuration = TimeSpan.FromDays(6) + TimeSpan.FromHours(20);
}
