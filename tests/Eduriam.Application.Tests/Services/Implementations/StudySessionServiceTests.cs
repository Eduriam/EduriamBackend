using System.Text;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class StudySessionServiceTests
{
    [Fact]
    public async Task SubmitStudySessionResultsAsync_WhenUserReminderEnabledAndSystemDisabled_ReenablesSystemGate()
    {
        await using var dbContext = TestDbContextFactory.CreateInMemory("study_session_reactivate");
        const int userId = 1;
        var sessionId = Guid.NewGuid();

        dbContext.Users.Add(new User
        {
            Id = userId,
            Name = "Test User",
            UserName = "test-user",
            Email = "test@example.com",
            Preferences = new Preferences
            {
                Notifications = new NotificationPreferences
                {
                    SmartStudyReminderEnabled = true,
                    SmartStudyReminderSystemEnabled = false
                }
            }
        });
        await dbContext.SaveChangesAsync();

        var sut = CreateSut(dbContext, userId, sessionId);

        await sut.SubmitStudySessionResultsAsync(sessionId, new StudySessionResultCreateModel { AtomProgress = [] });

        var notifications = await dbContext.Users
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.Notifications)
            .Where(u => u.Id == userId)
            .Select(u => u.Preferences!.Notifications)
            .SingleAsync();
        notifications.Should().NotBeNull();
        notifications!.SmartStudyReminderSystemEnabled.Should().BeTrue();
    }

    [Fact]
    public async Task SubmitStudySessionResultsAsync_WhenUserReminderDisabled_DoesNotReenableSystemGate()
    {
        await using var dbContext = TestDbContextFactory.CreateInMemory("study_session_no_reactivate");
        const int userId = 1;
        var sessionId = Guid.NewGuid();

        dbContext.Users.Add(new User
        {
            Id = userId,
            Name = "Test User",
            UserName = "test-user",
            Email = "test@example.com",
            Preferences = new Preferences
            {
                Notifications = new NotificationPreferences
                {
                    SmartStudyReminderEnabled = false,
                    SmartStudyReminderSystemEnabled = false
                }
            }
        });
        await dbContext.SaveChangesAsync();

        var sut = CreateSut(dbContext, userId, sessionId);

        await sut.SubmitStudySessionResultsAsync(sessionId, new StudySessionResultCreateModel { AtomProgress = [] });

        var notifications = await dbContext.Users
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.Notifications)
            .Where(u => u.Id == userId)
            .Select(u => u.Preferences!.Notifications)
            .SingleAsync();
        notifications.Should().NotBeNull();
        notifications!.SmartStudyReminderSystemEnabled.Should().BeFalse();
    }

    private static StudySessionService CreateSut(TestAppDbContext dbContext, int userId, Guid sessionId)
    {
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);

        var cache = Substitute.For<IDistributedCache>();
        cache.GetAsync(Arg.Is<string>(x => x == $"study-session:{sessionId}"), Arg.Any<CancellationToken>())
            .Returns(Encoding.UTF8.GetBytes(BuildCachedSessionJson(userId)));

        var streakService = Substitute.For<IStreakService>();
        streakService.ApplyAfterStudySessionCompletedAsync(userId).Returns(Array.Empty<int>());

        var achievementProgressService = Substitute.For<IAchievementProgressService>();
        achievementProgressService.AddReviewCompletionsAsync(userId, 1).Returns(Array.Empty<AchievementLevelUpNotification>());
        achievementProgressService.SyncStreakDaysAsync(userId).Returns(Array.Empty<AchievementLevelUpNotification>());

        var leagueProgressService = Substitute.For<ILeagueProgressService>();
        var noticeService = Substitute.For<INoticeService>();
        var certificateService = Substitute.For<ICertificateService>();
        var studyMapper = new StudyMapper();

        return new StudySessionService(dbContext, userContext, cache, studyMapper, certificateService, streakService, noticeService,
            achievementProgressService, leagueProgressService);
    }

    private static string BuildCachedSessionJson(int userId)
        => $$"""
           {
             "UserId": {{userId}},
             "AtomIds": [1],
             "Mode": {{(int)StudyBlockMode.Review}},
             "CourseId": null,
             "LessonId": null,
             "StartedAt": "2026-04-01T00:00:00Z"
           }
           """;
}
