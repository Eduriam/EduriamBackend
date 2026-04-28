using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class LeagueProgressServiceTests
{
    [Fact]
    public async Task TrackSessionCompletedAsync_WhenNoActiveTournament_DoesNothing()
    {
        await using var db = TestDbContextFactory.CreateInMemory("league_progress");
        var sut = new LeagueProgressService(db);

        await sut.TrackSessionCompletedAsync(userId: 1, scoreDelta: 1);

        db.TournamentGroupUsers.Local.Should().BeEmpty();
        db.TournamentGroups.Local.Should().BeEmpty();
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenScoreDeltaNonPositive_DoesNothing()
    {
        await using var db = TestDbContextFactory.CreateInMemory("league_progress");
        db.LeagueTournaments.Add(new LeagueTournament { CreatedAtUtc = DateTime.UtcNow, StartsAtUtc = DateTime.UtcNow.AddMinutes(-1) });
        await db.SaveChangesAsync();

        var sut = new LeagueProgressService(db);

        await sut.TrackSessionCompletedAsync(userId: 1, scoreDelta: 0);

        db.TournamentGroupUsers.Local.Should().BeEmpty();
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenParticipantExists_IncrementsScore_AndDoesNotCreateNewRow()
    {
        await using var db = TestDbContextFactory.CreateInMemory("league_progress");

        var tournament = new LeagueTournament { CreatedAtUtc = DateTime.UtcNow, StartsAtUtc = DateTime.UtcNow.AddMinutes(-1) };
        var group = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        var participant = new TournamentGroupUser
        {
            LeagueTournament = tournament,
            TournamentGroup = group,
            UserId = 1,
            JoinedAtUtc = DateTime.UtcNow.AddMinutes(-2),
            Score = 10,
            User = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze }
        };

        db.Add(participant);
        await db.SaveChangesAsync();

        var sut = new LeagueProgressService(db);

        await sut.TrackSessionCompletedAsync(userId: 1, scoreDelta: 5);

        participant.Score.Should().Be(15);
        db.TournamentGroupUsers.Local.Count.Should().Be(1);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenNoParticipant_ResolvesClosestGroupByLastJoin_AndAddsParticipantToThatGroup()
    {
        await using var db = TestDbContextFactory.CreateInMemory("league_progress");

        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddMinutes(-1) };

        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze };
        db.Users.Add(user);

        var groupFar = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        groupFar.Users.Add(new TournamentGroupUser { LeagueTournament = tournament, TournamentGroup = groupFar, UserId = 100, JoinedAtUtc = now.AddMinutes(-30), Score = 1, User = new User { Id = 100, Name = "x", UserName = "x", Email = "x@e.com" } });

        var groupNear = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 1 };
        groupNear.Users.Add(new TournamentGroupUser { LeagueTournament = tournament, TournamentGroup = groupNear, UserId = 101, JoinedAtUtc = now.AddSeconds(-5), Score = 1, User = new User { Id = 101, Name = "y", UserName = "y", Email = "y@e.com" } });

        db.TournamentGroups.AddRange(groupFar, groupNear);
        await db.SaveChangesAsync();

        var sut = new LeagueProgressService(db);

        await sut.TrackSessionCompletedAsync(userId: 1, scoreDelta: 3);

        var added = db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.Score.Should().Be(3);
        added.TournamentGroupId.Should().Be(groupNear.Id);
        added.LeagueTournamentId.Should().Be(tournament.Id);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenNoEligibleGroup_CreatesNewGroupWithIndex0_AndAssignsParticipantToIt()
    {
        await using var db = TestDbContextFactory.CreateInMemory("league_progress");

        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddMinutes(-1) };
        db.LeagueTournaments.Add(tournament);

        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze });
        await db.SaveChangesAsync();

        var sut = new LeagueProgressService(db);

        await sut.TrackSessionCompletedAsync(userId: 1, scoreDelta: 2);

        db.TournamentGroups.Local.Should().ContainSingle();
        var createdGroup = db.TournamentGroups.Local.Single();
        createdGroup.GroupIndex.Should().Be(0);
        createdGroup.Tier.Should().Be(LeagueType.Bronze);
        createdGroup.LeagueTournamentId.Should().Be(tournament.Id);

        var added = db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.TournamentGroup.Should().BeSameAs(createdGroup);
    }

}

