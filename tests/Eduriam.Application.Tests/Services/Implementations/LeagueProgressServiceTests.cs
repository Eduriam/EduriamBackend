using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Application.Options;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class LeagueProgressServiceTests : IDisposable
{
    private readonly TestAppDbContext _db;
    private readonly LeagueProgressService _service;

    public LeagueProgressServiceTests()
    {
        _db = TestDbContextFactory.CreateInMemory();
        _service = new LeagueProgressService(_db, Microsoft.Extensions.Options.Options.Create(new LeagueTournamentOptions()));
    }

    public void Dispose()
        => _db.Dispose();

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenNoActiveTournament_DoesNothing()
    {
        // Arrange
        _db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", Xp = 7 });
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 1);

        // Assert
        _db.TournamentGroupUsers.Local.Should().BeEmpty();
        _db.TournamentGroups.Local.Should().BeEmpty();
        _db.Users.Local.Single(u => u.Id == 1).Xp.Should().Be(8);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenScoreDeltaNonPositive_DoesNothing()
    {
        // Arrange
        _db.LeagueTournaments.Add(new LeagueTournament { CreatedAtUtc = DateTime.UtcNow, StartsAtUtc = DateTime.UtcNow.AddMinutes(-1) });
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 0);

        // Assert
        _db.TournamentGroupUsers.Local.Should().BeEmpty();
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenActiveTournamentHasEnded_DoesNothing()
    {
        // Arrange
        var now = DateTime.UtcNow;
        _db.LeagueTournaments.Add(new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddHours(-1), EndsAtUtc = now.AddMinutes(-1) });
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 1);

        // Assert
        _db.TournamentGroupUsers.Local.Should().BeEmpty();
        _db.TournamentGroups.Local.Should().BeEmpty();
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenUserMissing_DoesNothing()
    {
        // Arrange
        var now = DateTime.UtcNow;
        _db.LeagueTournaments.Add(new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddMinutes(-1) });
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 1);

        // Assert
        _db.TournamentGroupUsers.Local.Should().BeEmpty();
        _db.TournamentGroups.Local.Should().BeEmpty();
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenUserHasNoCurrentLeague_SetsDefaultIron_AndEnrollsIntoIronGroup()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddMinutes(-1) };
        _db.LeagueTournaments.Add(tournament);
        _db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = null });
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 2);
        await _db.SaveChangesAsync();

        // Assert
        (await _db.Users.FindAsync(1))!.CurrentLeague.Should().Be(LeagueType.Iron);

        var createdGroup = _db.TournamentGroups.Local.Single();
        createdGroup.Tier.Should().Be(LeagueType.Iron);

        var added = _db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.TournamentGroup.Should().BeSameAs(createdGroup);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenClosestGroupIsAtCapacity_CreatesNewGroupWithNextIndex()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddHours(-1) };

        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new LeagueProgressService(db, Microsoft.Extensions.Options.Options.Create(new LeagueTournamentOptions { MaxPlayersPerGroup = 1, SessionCompletionMatchGapMinutes = 60 }));

        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze });

        var fullGroup = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        fullGroup.Users.Add(new TournamentGroupUser
        {
            LeagueTournament = tournament,
            TournamentGroup = fullGroup,
            UserId = 100,
            JoinedAtUtc = now.AddMinutes(-10),
            Score = 1,
            User = new User { Id = 100, Name = "x", UserName = "x", Email = "x@e.com", CurrentLeague = LeagueType.Bronze }
        });

        db.StudySessionStatistics.Add(new StudySessionStatistics { UserId = 100, StartedAt = now.AddMinutes(-11), FinishedAt = now.AddMinutes(-10), SuccessRate = 100 });
        db.TournamentGroups.Add(fullGroup);
        await db.SaveChangesAsync();

        // Act
        await service.TrackSessionCompletedAsync(1, 1);
        await db.SaveChangesAsync();

        // Assert
        db.TournamentGroups.Local.Should().HaveCount(2);
        var created = db.TournamentGroups.Local.Single(x => x.GroupIndex == 1);

        var added = db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.TournamentGroupId.Should().Be(created.Id);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenLastCompletionIsWithinGap_ConsidersGroupEligible()
    {
        // Arrange
        const int gapMinutes = 10;

        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new LeagueProgressService(db, Microsoft.Extensions.Options.Options.Create(new LeagueTournamentOptions { SessionCompletionMatchGapMinutes = gapMinutes, MaxPlayersPerGroup = 20 }));

        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddHours(-1) };
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze });

        var group = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        group.Users.Add(new TournamentGroupUser
        {
            LeagueTournament = tournament,
            TournamentGroup = group,
            UserId = 100,
            JoinedAtUtc = now.AddMinutes(-30),
            Score = 1,
            User = new User { Id = 100, Name = "x", UserName = "x", Email = "x@e.com", CurrentLeague = LeagueType.Bronze }
        });

        // Give a small buffer to avoid DateTime.UtcNow drift during the call.
        var finishedAt = DateTime.UtcNow.AddMinutes(-gapMinutes).AddSeconds(30);
        db.StudySessionStatistics.Add(new StudySessionStatistics { UserId = 100, StartedAt = finishedAt.AddMinutes(-1), FinishedAt = finishedAt, SuccessRate = 100 });
        db.TournamentGroups.Add(group);
        await db.SaveChangesAsync();

        // Act
        await service.TrackSessionCompletedAsync(1, 1);
        await db.SaveChangesAsync();

        // Assert
        var added = db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.TournamentGroupId.Should().Be(group.Id);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenTwoGroupsHaveSameGap_PicksLowerGroupIndex()
    {
        // Arrange
        var now = DateTime.UtcNow;

        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new LeagueProgressService(db, Microsoft.Extensions.Options.Options.Create(new LeagueTournamentOptions { SessionCompletionMatchGapMinutes = 60, MaxPlayersPerGroup = 20 }));

        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddHours(-1) };
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze });

        var group0 = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        group0.Users.Add(new TournamentGroupUser { LeagueTournament = tournament, TournamentGroup = group0, UserId = 100, JoinedAtUtc = now.AddMinutes(-30), Score = 1, User = new User { Id = 100, Name = "x", UserName = "x", Email = "x@e.com" } });

        var group1 = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 1 };
        group1.Users.Add(new TournamentGroupUser { LeagueTournament = tournament, TournamentGroup = group1, UserId = 101, JoinedAtUtc = now.AddMinutes(-30), Score = 1, User = new User { Id = 101, Name = "y", UserName = "y", Email = "y@e.com" } });

        var finishedAt = now.AddMinutes(-5);
        db.StudySessionStatistics.AddRange(
            new StudySessionStatistics { UserId = 100, StartedAt = finishedAt.AddMinutes(-1), FinishedAt = finishedAt, SuccessRate = 100 },
            new StudySessionStatistics { UserId = 101, StartedAt = finishedAt.AddMinutes(-1), FinishedAt = finishedAt, SuccessRate = 100 });

        db.TournamentGroups.AddRange(group0, group1);
        await db.SaveChangesAsync();

        // Act
        await service.TrackSessionCompletedAsync(1, 1);
        await db.SaveChangesAsync();

        // Assert
        var added = db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.TournamentGroupId.Should().Be(group0.Id);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenParticipantExists_IncrementsScore_AndDoesNotCreateNewRow()
    {
        // Arrange
        var tournament = new LeagueTournament { CreatedAtUtc = DateTime.UtcNow, StartsAtUtc = DateTime.UtcNow.AddMinutes(-1) };
        var group = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze, Xp = 10 };
        var participant = new TournamentGroupUser
        {
            LeagueTournament = tournament,
            TournamentGroup = group,
            UserId = 1,
            JoinedAtUtc = DateTime.UtcNow.AddMinutes(-2),
            Score = 10,
            User = user
        };

        _db.Add(participant);
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 5);

        // Assert
        participant.Score.Should().Be(15);
        _db.TournamentGroupUsers.Local.Count.Should().Be(1);
        user.Xp.Should().Be(15);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenNoParticipant_ResolvesClosestGroupByCurrentTournamentSessionCompletion_AndAddsParticipantToThatGroup()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddHours(-1) };

        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze, Xp = 0 };
        _db.Users.Add(user);

        var groupFar = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        groupFar.Users.Add(new TournamentGroupUser { LeagueTournament = tournament, TournamentGroup = groupFar, UserId = 100, JoinedAtUtc = now.AddMinutes(-30), Score = 1, User = new User { Id = 100, Name = "x", UserName = "x", Email = "x@e.com" } });

        var groupNear = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 1 };
        groupNear.Users.Add(new TournamentGroupUser { LeagueTournament = tournament, TournamentGroup = groupNear, UserId = 101, JoinedAtUtc = now.AddSeconds(-5), Score = 1, User = new User { Id = 101, Name = "y", UserName = "y", Email = "y@e.com" } });

        _db.StudySessionStatistics.AddRange(
            new StudySessionStatistics { UserId = 100, StartedAt = now.AddMinutes(-31), FinishedAt = now.AddMinutes(-30), SuccessRate = 100 },
            new StudySessionStatistics { UserId = 101, StartedAt = now.AddSeconds(-35), FinishedAt = now.AddSeconds(-5), SuccessRate = 100 });

        _db.TournamentGroups.AddRange(groupFar, groupNear);
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 3);

        // Assert
        var added = _db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.Score.Should().Be(3);
        added.TournamentGroupId.Should().Be(groupNear.Id);
        added.LeagueTournamentId.Should().Be(tournament.Id);
        user.Xp.Should().Be(3);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenNoMatchByRecentSessionCompletion_CreatesSoloGroup()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddDays(-3) };

        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze, Xp = 2 };
        _db.Users.Add(user);

        var existingGroup = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };
        existingGroup.Users.Add(new TournamentGroupUser
        {
            LeagueTournament = tournament,
            TournamentGroup = existingGroup,
            UserId = 100,
            JoinedAtUtc = now.AddHours(-1),
            Score = 1,
            User = new User { Id = 100, Name = "x", UserName = "x", Email = "x@e.com", CurrentLeague = LeagueType.Bronze }
        });

        _db.StudySessionStatistics.Add(new StudySessionStatistics
        {
            UserId = 100,
            StartedAt = now.AddDays(-2).AddMinutes(-5),
            FinishedAt = now.AddDays(-2),
            SuccessRate = 100
        });

        _db.TournamentGroups.Add(existingGroup);
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 1);

        // Assert
        _db.TournamentGroups.Local.Should().HaveCount(2);
        var added = _db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.TournamentGroupId.Should().NotBe(existingGroup.Id);
        user.Xp.Should().Be(3);
    }

    [Fact]
    public async Task TrackSessionCompletedAsync_WhenNoEligibleGroup_CreatesNewGroupWithIndex0_AndAssignsParticipantToIt()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now, StartsAtUtc = now.AddMinutes(-1) };
        _db.LeagueTournaments.Add(tournament);

        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze, Xp = 0 };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // Act
        await _service.TrackSessionCompletedAsync(1, 2);

        // Assert
        _db.TournamentGroups.Local.Should().ContainSingle();
        var createdGroup = _db.TournamentGroups.Local.Single();
        createdGroup.GroupIndex.Should().Be(0);
        createdGroup.Tier.Should().Be(LeagueType.Bronze);
        createdGroup.LeagueTournamentId.Should().Be(tournament.Id);

        var added = _db.TournamentGroupUsers.Local.Single(x => x.UserId == 1);
        added.TournamentGroup.Should().BeSameAs(createdGroup);
        user.Xp.Should().Be(2);
    }

}

