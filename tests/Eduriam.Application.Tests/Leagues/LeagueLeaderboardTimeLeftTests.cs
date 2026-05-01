using Eduriam.Application.Leagues;
using FluentAssertions;

namespace Eduriam.Application.Tests.Leagues;

public sealed class LeagueLeaderboardTimeLeftTests
{
    [Fact]
    public void Format_WhenRemainingIsPositive_ReturnsIsoDuration()
    {
        // Arrange
        var now = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var start = now.AddHours(-2);

        // Act
        var result = LeagueLeaderboardTimeLeft.Format(now, start, 5);

        // Assert
        result.Should().Be("PT3H");
    }

    [Fact]
    public void Format_WhenTournamentAlreadyEnded_ReturnsZeroDuration()
    {
        // Arrange
        var now = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var start = now.AddHours(-10);

        // Act
        var result = LeagueLeaderboardTimeLeft.Format(now, start, 5);

        // Assert
        result.Should().Be("PT0S");
    }

    [Fact]
    public void Format_WhenRemainingIsExactlyZero_ReturnsZeroDuration()
    {
        // Arrange
        var now = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var start = now.AddHours(-5);

        // Act
        var result = LeagueLeaderboardTimeLeft.Format(now, start, 5);

        // Assert
        result.Should().Be("PT0S");
    }
}
