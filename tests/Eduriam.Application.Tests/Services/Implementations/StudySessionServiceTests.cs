using System.Text.Json;
using System.Text;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Application.Options;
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
    public async Task CreateStudySessionAsync_WhenNotEnrolledAndLearnLesson_EnrollsUserInCourse()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        const int courseId = 10;
        const int chapterId = 11;
        const int sectionId = 12;
        const int lessonId = 13;
        const int atomId = 14;

        dbContext.Users.Add(new User
        {
            Id = userId,
            Name = "Test User",
            UserName = "test-user",
            Email = "test@example.com",
            Energy = 10,
            EnergyResetAt = DateTime.UtcNow,
        });

        dbContext.Products.Add(new Product
        {
            Id = courseId,
            Type = ProductType.Course,
            Name = "Course",
            Description = "Desc",
            ThumbnailUrl = "thumb",
            LogoId = "logo",
            Premium = false
        });

        dbContext.Chapters.Add(new Chapter { Id = chapterId, CourseId = courseId, Name = "Ch", Order = 1 });
        dbContext.Sections.Add(new Section { Id = sectionId, ChapterId = chapterId, Name = "Sec", Order = 1 });
        dbContext.Lessons.Add(new Lesson { Id = lessonId, SectionId = sectionId, Name = "Lesson", ThumbnailUrl = "thumb", Order = 1 });

        dbContext.Atoms.Add(new Atom { Id = atomId, ObjectiveName = "Atom" });
        dbContext.LessonAtoms.Add(new LessonAtom { Id = 100, LessonId = lessonId, AtomId = atomId, Order = 1 });
        dbContext.StudyBlocks.Add(new StudyBlock
        {
            Id = 200,
            AtomId = atomId,
            Mode = StudyBlockMode.Learn,
            Type = StudyBlockType.Explanation,
            Order = 1,
            Content = JsonDocument.Parse("""{"text":"hi"}""")
        });
        await dbContext.SaveChangesAsync();

        var service = CreateServiceForCreateSession(dbContext, userId);

        // Act
        var resp = await service.CreateStudySessionAsync(new StudySessionCreateModel
        {
            LessonId = lessonId,
            Mode = StudyBlockMode.Learn
        });

        // Assert
        resp.StudyBlocks.Should().NotBeEmpty();

        var enrollments = await dbContext.UserProducts
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.ProductId == courseId)
            .ToListAsync();
        enrollments.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateStudySessionAsync_WhenAlreadyEnrolledAndLearnLesson_DoesNotCreateDuplicateEnrollment()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        const int courseId = 10;
        const int chapterId = 11;
        const int sectionId = 12;
        const int lessonId = 13;
        const int atomId = 14;

        dbContext.Users.Add(new User
        {
            Id = userId,
            Name = "Test User",
            UserName = "test-user",
            Email = "test@example.com",
            Energy = 10,
            EnergyResetAt = DateTime.UtcNow,
        });

        dbContext.Products.Add(new Product
        {
            Id = courseId,
            Type = ProductType.Course,
            Name = "Course",
            Description = "Desc",
            ThumbnailUrl = "thumb",
            LogoId = "logo",
            Premium = false
        });

        dbContext.Chapters.Add(new Chapter { Id = chapterId, CourseId = courseId, Name = "Ch", Order = 1 });
        dbContext.Sections.Add(new Section { Id = sectionId, ChapterId = chapterId, Name = "Sec", Order = 1 });
        dbContext.Lessons.Add(new Lesson { Id = lessonId, SectionId = sectionId, Name = "Lesson", ThumbnailUrl = "thumb", Order = 1 });

        dbContext.UserProducts.Add(new UserProduct { Id = 999, UserId = userId, ProductId = courseId, StudyMode = CourseStudyMode.Learn });

        dbContext.Atoms.Add(new Atom { Id = atomId, ObjectiveName = "Atom" });
        dbContext.LessonAtoms.Add(new LessonAtom { Id = 100, LessonId = lessonId, AtomId = atomId, Order = 1 });
        dbContext.StudyBlocks.Add(new StudyBlock
        {
            Id = 200,
            AtomId = atomId,
            Mode = StudyBlockMode.Learn,
            Type = StudyBlockType.Explanation,
            Order = 1,
            Content = JsonDocument.Parse("""{"text":"hi"}""")
        });
        await dbContext.SaveChangesAsync();

        var service = CreateServiceForCreateSession(dbContext, userId);

        // Act
        await service.CreateStudySessionAsync(new StudySessionCreateModel
        {
            LessonId = lessonId,
            Mode = StudyBlockMode.Learn
        });

        // Assert
        var enrollmentCount = await dbContext.UserProducts
            .AsNoTracking()
            .CountAsync(x => x.UserId == userId && x.ProductId == courseId);
        enrollmentCount.Should().Be(1);
    }

    [Fact]
    public async Task SubmitStudySessionResultsAsync_WhenUserReminderEnabledAndSystemDisabled_ReenablesSystemGate()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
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

        var service = CreateService(dbContext, userId, sessionId);

        // Act
        await service.SubmitStudySessionResultsAsync(sessionId, new StudySessionResultCreateModel { AtomProgress = [] });

        // Assert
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
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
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

        var service = CreateService(dbContext, userId, sessionId);

        // Act
        await service.SubmitStudySessionResultsAsync(sessionId, new StudySessionResultCreateModel { AtomProgress = [] });

        // Assert
        var notifications = await dbContext.Users
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.Notifications)
            .Where(u => u.Id == userId)
            .Select(u => u.Preferences!.Notifications)
            .SingleAsync();
        notifications.Should().NotBeNull();
        notifications!.SmartStudyReminderSystemEnabled.Should().BeFalse();
    }

    [Fact]
    public async Task SubmitStudySessionResultsAsync_WhenAtomProgressContainsDuplicateAtoms_AwardsXpPerDistinctAtom()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var sessionId = Guid.NewGuid();

        dbContext.Users.Add(new User
        {
            Id = userId,
            Name = "Test User",
            UserName = "test-user",
            Email = "test@example.com",
        });
        await dbContext.SaveChangesAsync();

        var leagueProgressService = Substitute.For<ILeagueProgressService>();
        var service = CreateService(dbContext, userId, sessionId, leagueProgressService, xpPerAtom: 2);

        var model = new StudySessionResultCreateModel
        {
            AtomProgress =
            [
                new AtomProgressCreateModel { AtomId = 1, Rating = 100 },
                new AtomProgressCreateModel { AtomId = 1, Rating = 100 },
                new AtomProgressCreateModel { AtomId = 2, Rating = 100 },
            ]
        };

        // Act
        await service.SubmitStudySessionResultsAsync(sessionId, model);

        // Assert
        await leagueProgressService.Received(1).TrackSessionCompletedAsync(userId, 4);
    }

    private static StudySessionService CreateService(TestAppDbContext dbContext, int userId, Guid sessionId)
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
        var learningOptions = Microsoft.Extensions.Options.Options.Create(new LearningOptions { XpPerAtom = 2 });
        var noticeService = Substitute.For<INoticeService>();
        var certificateService = Substitute.For<ICertificateService>();
        var studyMapper = new StudyMapper();

        return new StudySessionService(dbContext, userContext, cache, studyMapper, certificateService, streakService, noticeService,
            achievementProgressService, leagueProgressService, learningOptions);
    }

    private static StudySessionService CreateServiceForCreateSession(TestAppDbContext dbContext, int userId)
    {
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);

        var cache = Substitute.For<IDistributedCache>();
        cache.SetAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<DistributedCacheEntryOptions>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        cache.RemoveAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(Task.CompletedTask);

        var streakService = Substitute.For<IStreakService>();
        streakService.ApplyAfterStudySessionCompletedAsync(userId).Returns(Array.Empty<int>());

        var achievementProgressService = Substitute.For<IAchievementProgressService>();
        achievementProgressService.AddReviewCompletionsAsync(userId, 1).Returns(Array.Empty<AchievementLevelUpNotification>());
        achievementProgressService.SyncStreakDaysAsync(userId).Returns(Array.Empty<AchievementLevelUpNotification>());

        var leagueProgressService = Substitute.For<ILeagueProgressService>();
        var learningOptions = Microsoft.Extensions.Options.Options.Create(new LearningOptions { XpPerAtom = 2 });
        var noticeService = Substitute.For<INoticeService>();
        var certificateService = Substitute.For<ICertificateService>();
        var studyMapper = new StudyMapper();

        return new StudySessionService(dbContext, userContext, cache, studyMapper, certificateService, streakService, noticeService,
            achievementProgressService, leagueProgressService, learningOptions);
    }

    private static StudySessionService CreateService(TestAppDbContext dbContext, int userId, Guid sessionId, ILeagueProgressService leagueProgressService,
        int xpPerAtom)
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

        var noticeService = Substitute.For<INoticeService>();
        var certificateService = Substitute.For<ICertificateService>();
        var studyMapper = new StudyMapper();
        var learningOptions = Microsoft.Extensions.Options.Options.Create(new LearningOptions { XpPerAtom = xpPerAtom });

        return new StudySessionService(dbContext, userContext, cache, studyMapper, certificateService, streakService, noticeService,
            achievementProgressService, leagueProgressService, learningOptions);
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
