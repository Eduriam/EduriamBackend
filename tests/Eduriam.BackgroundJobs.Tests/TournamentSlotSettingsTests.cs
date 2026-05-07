using Eduriam.BackgroundJobs.Features.Leagues;
using FluentAssertions;

namespace Eduriam.BackgroundJobs.Tests;

public sealed class TournamentSlotSettingsTests
{
    private readonly TournamentSlotSettings _settings = new()
    {
        DefaultPromotionSlots = 2,
        DefaultDemotionSlots = 3,
        BottomLeaguePromotionSlots = 4,
        BottomLeagueDemotionSlots = 0,
        TopLeaguePromotionSlots = 0,
        TopLeagueDemotionSlots = 5
    };

    [Fact]
    public void GetPromotionSlots_WhenLeagueIsIron_ReturnsBottomLeaguePromotionSlots()
    {
        // Act
        var result = _settings.GetPromotionSlots(LeagueType.Iron);

        // Assert
        result.Should().Be(4);
    }

    [Fact]
    public void GetPromotionSlots_WhenLeagueIsMythic_ReturnsTopLeaguePromotionSlots()
    {
        // Act
        var result = _settings.GetPromotionSlots(LeagueType.Mythic);

        // Assert
        result.Should().Be(0);
    }

    [Fact]
    public void GetDemotionSlots_WhenLeagueIsMiddleTier_ReturnsDefaultDemotionSlots()
    {
        // Act
        var result = _settings.GetDemotionSlots(LeagueType.Gold);

        // Assert
        result.Should().Be(3);
    }
}
