using Eduriam.Application.Models.Internal;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Enums;
using FluentAssertions;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class TournamentSettlementServiceTests
{
    [Fact]
    public async Task ApplyAsync_WhenMythicFirstPlace_CallsBothAchievementHandlers_AndEmitsEarnedNoticesAfterSave()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemorySpy("tournament_settlement");
        var achievement = Substitute.For<IAchievementProgressService>();
        var notices = Substitute.For<INoticeService>();

        var anyN = new AchievementLevelUpNotification(1, "n1", "d1");
        var mythicN = new AchievementLevelUpNotification(2, "n2", "d2");
        achievement.OnLeagueFirstPlaceAnyAsync(10).Returns([anyN]);
        achievement.OnLeagueFirstPlaceMythicAsync(10).Returns([mythicN]);
        achievement.SyncLeagueTierAsync(Arg.Any<int>()).Returns([]);

        var sut = new TournamentSettlementService(db, achievement, notices);
        var request = new TournamentSettlementRequest
        {
            FirstPlaces =
            [
                new FirstPlaceItem { UserId = 10, LeagueDuringTournament = (int)LeagueType.Mythic }
            ],
            LeagueChanges = []
        };

        // Act
        await sut.ApplyAsync(request);

        // Assert
        await achievement.Received(1).OnLeagueFirstPlaceAnyAsync(10);
        await achievement.Received(1).OnLeagueFirstPlaceMythicAsync(10);

        Received.InOrder(async () =>
        {
            await db.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
            await notices.Received(1).TryAddAchievementEarnedNoticeAsync(10, 1, "n1", "d1", string.Empty);
            await notices.Received(1).TryAddAchievementEarnedNoticeAsync(10, 2, "n2", "d2", string.Empty);
        });
    }

    [Fact]
    public async Task ApplyAsync_WhenNonMythicFirstPlace_DoesNotCallMythicAchievementHandler()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemorySpy("tournament_settlement");
        var achievement = Substitute.For<IAchievementProgressService>();
        var notices = Substitute.For<INoticeService>();

        achievement.OnLeagueFirstPlaceAnyAsync(10).Returns([]);
        achievement.SyncLeagueTierAsync(Arg.Any<int>()).Returns([]);

        var sut = new TournamentSettlementService(db, achievement, notices);
        var request = new TournamentSettlementRequest
        {
            FirstPlaces =
            [
                new FirstPlaceItem { UserId = 10, LeagueDuringTournament = (int)LeagueType.Bronze }
            ],
            LeagueChanges = []
        };

        // Act
        await sut.ApplyAsync(request);

        // Assert
        await achievement.Received(1).OnLeagueFirstPlaceAnyAsync(10);
        await achievement.DidNotReceive().OnLeagueFirstPlaceMythicAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task ApplyAsync_WhenLeagueChangePromoted_AddsPromotedNotice_WhenDemoted_AddsDemotedNotice()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemorySpy("tournament_settlement");
        var achievement = Substitute.For<IAchievementProgressService>();
        var notices = Substitute.For<INoticeService>();

        achievement.SyncLeagueTierAsync(Arg.Any<int>()).Returns([]);
        achievement.OnLeagueFirstPlaceAnyAsync(Arg.Any<int>()).Returns([]);

        var sut = new TournamentSettlementService(db, achievement, notices);
        var request = new TournamentSettlementRequest
        {
            LeagueChanges =
            [
                new LeagueChangeItem { UserId = 10, TargetLeague = (int)LeagueType.Silver, Promoted = true },
                new LeagueChangeItem { UserId = 11, TargetLeague = (int)LeagueType.Bronze, Promoted = false }
            ],
            FirstPlaces = []
        };

        // Act
        await sut.ApplyAsync(request);

        // Assert
        await notices.Received(1).TryAddLeaguePromotedNoticeAsync(10, LeagueType.Silver);
        await notices.Received(1).TryAddLeagueDemotedNoticeAsync(11, LeagueType.Bronze);
    }

}
