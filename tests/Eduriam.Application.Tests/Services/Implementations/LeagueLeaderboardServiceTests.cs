using Eduriam.Application.Mappers;
using Eduriam.Application.Options;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class LeagueLeaderboardServiceTests : IDisposable
{
    private readonly TestAppDbContext _db;
    private readonly ICurrentUserContext _currentUserContext;
    private readonly LeagueTournamentOptions _options;
    private readonly LeagueLeaderboardService _service;

    public LeagueLeaderboardServiceTests()
    {
        _db = TestDbContextFactory.CreateInMemory();
        _currentUserContext = Substitute.For<ICurrentUserContext>();
        _currentUserContext.UserId.Returns(1);
        _options = new LeagueTournamentOptions { ActiveWeekDurationHours = 10 };
        _service = new LeagueLeaderboardService(_db, _currentUserContext, new UserMapper(), Microsoft.Extensions.Options.Options.Create(_options));
    }

    public void Dispose()
        => _db.Dispose();

    [Fact]
    public async Task GetMyLeaderboardAsync_WhenNoActiveTournament_ReturnsNull()
    {
        // Act
        var result = await _service.GetMyLeaderboardAsync();

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetMyLeaderboardAsync_WhenUserHasNoPlacement_ReturnsNull()
    {
        // Arrange
        _db.LeagueTournaments.Add(new LeagueTournament { CreatedAtUtc = DateTime.UtcNow, StartsAtUtc = DateTime.UtcNow.AddHours(-1) });
        await _db.SaveChangesAsync();

        // Act
        var result = await _service.GetMyLeaderboardAsync();

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetMyLeaderboardAsync_WhenPlacementExists_ReturnsOrderedUsersAndComputedMetadata()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tournament = new LeagueTournament { CreatedAtUtc = now.AddHours(-2), StartsAtUtc = now.AddHours(-2) };
        var group = new TournamentGroup { LeagueTournament = tournament, Tier = LeagueType.Bronze, GroupIndex = 0 };

        _db.Users.AddRange(
            new User { Id = 1, Name = "Mine", UserName = "mine", Email = "mine@example.com", CurrentLeague = LeagueType.Bronze },
            new User { Id = 2, Name = "Top", UserName = "top", Email = "top@example.com", CurrentLeague = LeagueType.Bronze });

        _db.TournamentGroupUsers.AddRange(
            new TournamentGroupUser
            {
                LeagueTournament = tournament,
                TournamentGroup = group,
                UserId = 2,
                JoinedAtUtc = now.AddMinutes(-20),
                Score = 100
            },
            new TournamentGroupUser
            {
                LeagueTournament = tournament,
                TournamentGroup = group,
                UserId = 1,
                JoinedAtUtc = now.AddMinutes(-10),
                Score = 80
            });
        await _db.SaveChangesAsync();

        // Act
        var result = await _service.GetMyLeaderboardAsync();

        // Assert
        result.Should().NotBeNull();
        result!.CurrentLeague.Should().Be(LeagueType.Bronze);
        result.Users.Should().HaveCount(2);
        result.Users[0].Id.Should().Be("2");
        result.Users[0].Rank.Should().Be(1);
        result.Users[1].Id.Should().Be("1");
        result.Users[1].Rank.Should().Be(2);
        result.TimeLeft.Should().NotBeNullOrWhiteSpace();
        result.Zones.PromotionZoneEndIndex.Should().BeGreaterThanOrEqualTo(-1);
        result.Zones.DemotionZoneStartIndex.Should().BeGreaterThanOrEqualTo(-1);
    }
}
