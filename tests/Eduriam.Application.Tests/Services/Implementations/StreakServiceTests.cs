using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using FluentAssertions;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class StreakServiceTests
{
    [Fact]
    public async Task ApplyAfterStudySessionCompletedAsync_WhenSameLocalDay_ReturnsEmptyAndDoesNotChangeStreak()
    {
        // Arrange
        var clock = new TestUtcClock(new DateTime(2026, 04, 28, 10, 00, 00, DateTimeKind.Utc));
        await using var db = TestDbContextFactory.CreateInMemory();

        var user = new User
        {
            Id = 1,
            Name = "n",
            UserName = "u",
            Email = "e@example.com",
            StreakTimeZoneId = "UTC",
            Streak = 7,
            LastStreakLocalActivityDate = DateOnly.FromDateTime(clock.UtcNow)
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var service = new StreakService(db, clock);

        // Act
        var milestones = await service.ApplyAfterStudySessionCompletedAsync(1);

        // Assert
        milestones.Should().BeEmpty();
        user.Streak.Should().Be(7);
        user.LastStreakLocalActivityDate.Should().Be(DateOnly.FromDateTime(clock.UtcNow));
    }

    [Fact]
    public async Task ApplyAfterStudySessionCompletedAsync_WhenFirstActivity_SetsStreakTo1_AndUpdatesLastActivity()
    {
        // Arrange
        var clock = new TestUtcClock(new DateTime(2026, 04, 28, 10, 00, 00, DateTimeKind.Utc));
        await using var db = TestDbContextFactory.CreateInMemory();

        var user = new User
        {
            Id = 1,
            Name = "n",
            UserName = "u",
            Email = "e@example.com",
            StreakTimeZoneId = "UTC",
            Streak = 0,
            LastStreakLocalActivityDate = null
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var service = new StreakService(db, clock);

        // Act
        var milestones = await service.ApplyAfterStudySessionCompletedAsync(1);

        // Assert
        milestones.Should().BeEmpty();
        user.Streak.Should().Be(1);
        user.LastStreakLocalActivityDate.Should().Be(DateOnly.FromDateTime(clock.UtcNow));
    }

    [Fact]
    public async Task ApplyAfterStudySessionCompletedAsync_WhenConsecutiveDay_IncrementsStreak()
    {
        // Arrange
        var clock = new TestUtcClock(new DateTime(2026, 04, 28, 10, 00, 00, DateTimeKind.Utc));
        await using var db = TestDbContextFactory.CreateInMemory();

        var user = new User
        {
            Id = 1,
            Name = "n",
            UserName = "u",
            Email = "e@example.com",
            StreakTimeZoneId = "UTC",
            Streak = 9,
            LastStreakLocalActivityDate = DateOnly.FromDateTime(clock.UtcNow.AddDays(-1))
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var service = new StreakService(db, clock);

        // Act
        var milestones = await service.ApplyAfterStudySessionCompletedAsync(1);

        // Assert
        milestones.Should().BeEquivalentTo([10]);
        user.Streak.Should().Be(10);
        user.LastStreakLocalActivityDate.Should().Be(DateOnly.FromDateTime(clock.UtcNow));
    }

    [Fact]
    public async Task ApplyAfterStudySessionCompletedAsync_WhenGap_ResetsStreakTo1()
    {
        // Arrange
        var clock = new TestUtcClock(new DateTime(2026, 04, 28, 10, 00, 00, DateTimeKind.Utc));
        await using var db = TestDbContextFactory.CreateInMemory();

        var user = new User
        {
            Id = 1,
            Name = "n",
            UserName = "u",
            Email = "e@example.com",
            StreakTimeZoneId = "UTC",
            Streak = 100,
            LastStreakLocalActivityDate = DateOnly.FromDateTime(clock.UtcNow.AddDays(-3))
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        var service = new StreakService(db, clock);

        // Act
        var milestones = await service.ApplyAfterStudySessionCompletedAsync(1);

        // Assert
        milestones.Should().BeEmpty();
        user.Streak.Should().Be(1);
        user.LastStreakLocalActivityDate.Should().Be(DateOnly.FromDateTime(clock.UtcNow));
    }

    [Fact]
    public async Task ApplyAfterStudySessionCompletedAsync_WhenUserMissing_ThrowsNotFoundException()
    {
        // Arrange
        var clock = new TestUtcClock(new DateTime(2026, 04, 28, 10, 00, 00, DateTimeKind.Utc));
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new StreakService(db, clock);

        // Act
        var act = () => service.ApplyAfterStudySessionCompletedAsync(123);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.UserNotFound);
    }

}

