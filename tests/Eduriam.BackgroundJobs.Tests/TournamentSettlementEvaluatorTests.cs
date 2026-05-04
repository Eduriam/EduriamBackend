using Eduriam.BackgroundJobs.Features.Leagues;
using FluentAssertions;

namespace Eduriam.BackgroundJobs.Tests;

public sealed class TournamentSettlementEvaluatorTests
{
    private readonly TournamentSlotSettings _slots = new()
    {
        DefaultPromotionSlots = 1,
        DefaultDemotionSlots = 1,
        BottomLeaguePromotionSlots = 1,
        BottomLeagueDemotionSlots = 0,
        TopLeaguePromotionSlots = 0,
        TopLeagueDemotionSlots = 1
    };

    [Fact]
    public void Evaluate_WhenParticipantsExist_ComputesRanksLeagueChangesAndFirstPlace()
    {
        // Arrange
        var participants = new List<TournamentParticipantSnapshot>
        {
            new(1, 10, LeagueType.Bronze),
            new(2, 11, LeagueType.Bronze),
            new(3, 12, LeagueType.Bronze)
        };

        // Act
        var result = TournamentSettlementEvaluator.Evaluate(participants, _slots);

        // Assert
        result.ParticipantIds.Should().Equal(1, 2, 3);
        result.ResultRanks.Should().Equal(1, 2, 3);
        result.FirstPlace.Should().NotBeNull();
        result.FirstPlace!.UserId.Should().Be(10);
        result.LeagueChanges.Should().HaveCount(2);
        result.LeagueChanges[0].UserId.Should().Be(10);
        result.LeagueChanges[0].Promoted.Should().BeTrue();
        result.LeagueChanges[1].UserId.Should().Be(12);
        result.LeagueChanges[1].Promoted.Should().BeFalse();
    }

    [Fact]
    public void Evaluate_WhenLeagueAtBoundaries_DoesNotMoveOutsideRange()
    {
        // Arrange
        var participants = new List<TournamentParticipantSnapshot>
        {
            new(1, 10, LeagueType.Mythic),
            new(2, 11, LeagueType.Iron)
        };

        // Act
        var result = TournamentSettlementEvaluator.Evaluate(participants, _slots);

        // Assert
        result.LeagueChanges.Should().BeEmpty();
    }

    [Fact]
    public void CreatePayload_WhenNoChangesAndNoFirstPlaces_ReturnsNull()
    {
        // Arrange
        var leagueChanges = new List<LeagueChangeItemDto>();
        var firstPlaces = new List<FirstPlaceItemDto>();

        // Act
        var result = TournamentSettlementEvaluator.CreatePayload(leagueChanges, firstPlaces);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void CreatePayload_WhenDataExists_ReturnsPayload()
    {
        // Arrange
        var leagueChanges = new List<LeagueChangeItemDto> { new() { UserId = 1, TargetLeague = 2, Promoted = true } };
        var firstPlaces = new List<FirstPlaceItemDto>();

        // Act
        var result = TournamentSettlementEvaluator.CreatePayload(leagueChanges, firstPlaces);

        // Assert
        result.Should().NotBeNull();
        result!.HasAny.Should().BeTrue();
        result.LeagueChanges.Should().HaveCount(1);
    }
}
