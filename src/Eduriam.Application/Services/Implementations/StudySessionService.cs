using System.Text.Json;
using Eduriam.Application.Energy;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Data;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Eduriam.Application.Mappers;
using Eduriam.Application.Options;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services.Implementations;

public class StudySessionService(AppDbContext dbContext, ICurrentUserContext userContext, IDistributedCache cache,
    StudyMapper studyMapper, ICertificateService certificateService, IStreakService streakService,
    INoticeService noticeService, IAchievementProgressService achievementProgressService, ILeagueProgressService leagueProgressService,
    IOptions<LearningOptions> learningOptions)
    : IStudySessionService
{
    private const string SessionCachePrefix = "study-session:";
    private const int MaxFallbackReviewAtoms = 10;
    private static readonly TimeSpan SessionExpiration = TimeSpan.FromMinutes(30);
    private readonly LearningOptions _learningOptions = learningOptions.Value;

    public async Task<StudySessionModel> CreateStudySessionAsync(StudySessionCreateModel model)
    {
        if (model.Mode == StudyBlockMode.Learn && model.LessonId.HasValue)
            await EnsureEnrollmentForLearnLessonAsync(userContext.UserId, model.LessonId.Value);

        await ValidateEnrollmentAsync(userContext.UserId, model.LessonId, model.CourseId);

        var user = await dbContext.Users
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var utcNow = DateTime.UtcNow;
        var needsSave = UserEnergyPolicy.RefreshIfDue(user, utcNow);
        if (UserEnergyPolicy.ClampEnergyForActivePremium(user, utcNow))
            needsSave = true;

        if (!UserEnergyPolicy.HasActivePremiumPeriod(user, utcNow))
        {
            if (user.Energy <= 0)
                throw new HandledException(ErrorCodes.StudySessions.InsufficientEnergy);

            user.Energy--;
            needsSave = true;
        }

        if (needsSave)
            await dbContext.SaveChangesAsync();

        var mode = model.Mode!.Value;
        var sessionId = Guid.NewGuid();

        var learnContext = await ResolveLearnContextAsync(mode, model);
        var blocks = await LoadStudyBlocksAsync(mode, learnContext, model);
        await CacheSessionAsync(sessionId, mode, learnContext, blocks);

        return new StudySessionModel
        {
            Id = sessionId,
            StudyBlocks = studyMapper.ToStudySessionBlockModels(blocks).ToList()
        };
    }

    private async Task<(int? CourseId, int? LessonId)> ResolveLearnContextAsync(StudyBlockMode mode, StudySessionCreateModel model)
    {
        if (mode != StudyBlockMode.Learn)
            return (null, null);

        return await ResolveCourseAndLessonForLearnAsync(
            userContext.UserId,
            model.LessonId,
            model.CourseId);
    }

    private async Task<List<StudyBlock>> LoadStudyBlocksAsync(StudyBlockMode mode, (int? CourseId, int? LessonId) learnContext,
        StudySessionCreateModel model)
        => mode switch
        {
            StudyBlockMode.Learn => await GetLearnBlocksAsync(learnContext.LessonId!.Value),
            StudyBlockMode.Review => await GetReviewBlocksAsync(userContext.UserId, model.LessonId, model.CourseId),
            _ => throw new HandledException(ErrorCodes.StudySessions.InvalidStudySessionMode)
        };

    private async Task CacheSessionAsync(Guid sessionId, StudyBlockMode mode, (int? CourseId, int? LessonId) learnContext,
        IEnumerable<StudyBlock> blocks)
    {
        var atomIds = blocks.Select(b => b.AtomId)
            .Distinct()
            .ToHashSet();

        var cachedSession = new CachedStudySession(userContext.UserId, atomIds, mode, learnContext.CourseId, learnContext.LessonId, DateTime.UtcNow);

        await cache.SetStringAsync(SessionCachePrefix + sessionId, JsonSerializer.Serialize(cachedSession),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = SessionExpiration
            });
    }

    public async Task SubmitStudySessionResultsAsync(Guid sessionId, StudySessionResultCreateModel model)
    {
        var cachedSession = await GetCachedSessionOrThrowAsync(sessionId);
        await ReactivateSmartReminderSystemGateIfNeededAsync();
        PersistStudySessionStatistics(cachedSession, model);
        await PersistAtomProgressAsync(model);
        var lessonJustCompleted = await MarkLessonCompletedIfNeededAsync(cachedSession);
        LessonChestAward? chestAward = null;
        if (lessonJustCompleted)
            chestAward = await AwardLessonCompletionChestAsync(cachedSession);

        var streakMilestones = await streakService.ApplyAfterStudySessionCompletedAsync(userContext.UserId);

        var achievementNotices = new List<AchievementLevelUpNotification>();
        var userId = userContext.UserId;
        if (lessonJustCompleted)
        {
            achievementNotices.AddRange(await achievementProgressService.AddLessonCompletionsAsync(userId, 1));
            if (IsPerfectLessonCompletion(model.AtomProgress))
                achievementNotices.AddRange(await achievementProgressService.AddPerfectLessonCompletionsAsync(userId, 1));
        }

        if (cachedSession.Mode == StudyBlockMode.Review)
            achievementNotices.AddRange(await achievementProgressService.AddReviewCompletionsAsync(userId, 1));

        achievementNotices.AddRange(await achievementProgressService.SyncStreakDaysAsync(userId));

        var distinctAtomCount = model.AtomProgress
            .Where(x => x.AtomId.HasValue)
            .Select(x => x.AtomId!.Value)
            .Distinct()
            .Count();
        var xpDelta = distinctAtomCount * _learningOptions.XpPerAtom;
        await leagueProgressService.TrackSessionCompletedAsync(userId, xpDelta);

        // Persist progress/awards before emitting notices so notifications are backed by committed state.
        await cache.RemoveAsync(SessionCachePrefix + sessionId);
        await dbContext.SaveChangesAsync();

        if (chestAward is not null)
        {
            await noticeService.TryAddChestRewardNoticeAsync(
                userContext.UserId,
                chestAward.UserChest.Id,
                chestAward.UserChest.LessonId,
                chestAward.UserChest.ChestId,
                chestAward.ChestTemplateName,
                chestAward.UserChest.Value);
        }

        foreach (var m in streakMilestones)
            await noticeService.TryAddStreakMilestoneNoticeAsync(userContext.UserId, m);

        foreach (var n in achievementNotices)
            await noticeService.TryAddAchievementEarnedNoticeAsync(userId, n.AchievementId, n.Name, n.Description, string.Empty);

        await CompleteCourseAndGenerateCertificateIfNeededAsync(cachedSession);
    }

    private async Task ReactivateSmartReminderSystemGateIfNeededAsync()
    {
        var notifications = await dbContext.Users
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.Notifications)
            .Where(u => u.Id == userContext.UserId)
            .Select(u => u.Preferences!.Notifications)
            .FirstOrDefaultAsync();

        if (notifications is null)
            return;

        if (notifications.SmartStudyReminderEnabled && !notifications.SmartStudyReminderSystemEnabled)
            notifications.SmartStudyReminderSystemEnabled = true;
    }

    private static bool IsPerfectLessonCompletion(IReadOnlyList<AtomProgressCreateModel> atomProgress)
    {
        if (atomProgress.Count == 0)
            return false;
        return atomProgress.Average(x => x.Rating!.Value) == 100;
    }

    private void PersistStudySessionStatistics(CachedStudySession cachedSession, StudySessionResultCreateModel model)
    {
        dbContext.StudySessionStatistics.Add(new StudySessionStatistics
        {
            UserId = userContext.UserId,
            StartedAt = cachedSession.StartedAt,
            FinishedAt = DateTime.UtcNow,
            SuccessRate = model.AtomProgress.Count == 0
                ? 0
                : (decimal)model.AtomProgress.Average(x => x.Rating!.Value)
        });
    }

    private async Task<CachedStudySession> GetCachedSessionOrThrowAsync(Guid sessionId)
    {
        var sessionJson = await cache.GetStringAsync(SessionCachePrefix + sessionId);
        if (sessionJson is null)
            throw new NotFoundException(ErrorCodes.StudySessions.StudySessionNotFoundOrExpired);

        var cachedSession = JsonSerializer.Deserialize<CachedStudySession>(sessionJson)
            ?? throw new NotFoundException(ErrorCodes.StudySessions.StudySessionNotFoundOrExpired);

        if (cachedSession.UserId != userContext.UserId)
            throw new ForbiddenException(ErrorCodes.StudySessions.StudySessionForbidden);

        return cachedSession;
    }

    private async Task PersistAtomProgressAsync(StudySessionResultCreateModel model)
    {
        var atomIds = model.AtomProgress
            .Select(x => x.AtomId!.Value)
            .Distinct()
            .ToList();

        if (atomIds.Count == 0)
            return;

        var existing = await dbContext.UserAtomProgress
            .Where(p => p.UserId == userContext.UserId && atomIds.Contains(p.AtomId))
            .ToListAsync();

        var byAtomId = existing.ToDictionary(p => p.AtomId);

        foreach (var atomProgress in model.AtomProgress)
        {
            var atomId = atomProgress.AtomId!.Value;
            if (!byAtomId.TryGetValue(atomId, out var progress))
            {
                progress = new UserAtomProgress
                {
                    UserId = userContext.UserId,
                    AtomId = atomId,
                    Repetitions = 0,
                    Interval = 0,
                    Easiness = 2.5,
                    ItemState = LessonItemState.New
                };
                dbContext.UserAtomProgress.Add(progress);
                byAtomId[atomId] = progress;
            }

            UpdateUserProgress(progress, atomProgress.Rating!.Value);
        }
    }

    private async Task<bool> MarkLessonCompletedIfNeededAsync(CachedStudySession cachedSession)
    {
        if (cachedSession.Mode != StudyBlockMode.Learn || !cachedSession.LessonId.HasValue)
            return false;

        var userLesson = await dbContext.UserLessons
            .FirstOrDefaultAsync(ul => ul.UserId == userContext.UserId && ul.LessonId == cachedSession.LessonId.Value);

        if (userLesson is null)
        {
            dbContext.UserLessons.Add(new UserLesson
            {
                UserId = userContext.UserId,
                LessonId = cachedSession.LessonId.Value,
                IsCompleted = true
            });
            return true;
        }

        if (userLesson.IsCompleted)
            return false;

        userLesson.IsCompleted = true;
        return true;
    }

    private async Task<LessonChestAward?> AwardLessonCompletionChestAsync(CachedStudySession cachedSession)
    {
        if (!cachedSession.LessonId.HasValue)
            return null;

        var lessonId = cachedSession.LessonId.Value;

        var alreadyAwarded = await dbContext.UserChests
            .AsNoTracking()
            .AnyAsync(x => x.UserId == userContext.UserId && x.LessonId == lessonId);

        if (alreadyAwarded)
            return null;

        var chest = await dbContext.Chests
            .AsNoTracking()
            .FirstOrDefaultAsync()
            ?? throw new InternalServerErrorException(ErrorCodes.StudySessions.NoChestsConfigured);

        var value = Random.Shared.Next(chest.MinValue, chest.MaxValue + 1);

        var row = new UserChest
        {
            UserId = userContext.UserId,
            ChestId = chest.Id,
            LessonId = lessonId,
            Value = value,
            AwardedAt = DateTime.UtcNow
        };
        dbContext.UserChests.Add(row);
        return new LessonChestAward(row, chest.Name);
    }

    private async Task CompleteCourseAndGenerateCertificateIfNeededAsync(CachedStudySession cachedSession)
    {
        if (cachedSession.Mode != StudyBlockMode.Learn || !cachedSession.CourseId.HasValue)
            return;

        var courseId = cachedSession.CourseId.Value;
        if (!await dbContext.Products.AnyAsync(c => c.Id == courseId && c.Type == ProductType.Course))
            throw new NotFoundException(ErrorCodes.Courses.CourseNotFound);

        var userProduct = await dbContext.UserProducts
            .FirstOrDefaultAsync(up => up.UserId == userContext.UserId && up.ProductId == courseId);

        if (userProduct is null)
        {
            userProduct = new UserProduct
            {
                UserId = userContext.UserId,
                ProductId = courseId,
                StudyMode = CourseStudyMode.Learn
            };
            dbContext.UserProducts.Add(userProduct);
            await dbContext.SaveChangesAsync();
        }

        var courseAchievementNotices = await EnsureUserCourseCompletedAtAsync(userProduct, courseId);
        foreach (var n in courseAchievementNotices)
            await noticeService.TryAddAchievementEarnedNoticeAsync(userContext.UserId, n.AchievementId, n.Name, n.Description, string.Empty);

        await certificateService.GenerateCertificateAsync(userProduct.Id);
    }

    private async Task<IReadOnlyList<AchievementLevelUpNotification>> EnsureUserCourseCompletedAtAsync(UserProduct userProduct,
        int courseId)
    {
        var empty = Array.Empty<AchievementLevelUpNotification>();
        if (userProduct.CompletedAt.HasValue)
            return empty;

        var totalLessons = await dbContext.Lessons
            .AsNoTracking()
            .CountAsync(l => l.Section.Chapter.CourseId == courseId);

        if (totalLessons <= 0)
            return empty;

        var completedLessons = await dbContext.UserLessons
            .CountAsync(ul => ul.UserId == userContext.UserId
                              && ul.IsCompleted
                              && ul.Lesson.Section.Chapter.CourseId == courseId);

        if (completedLessons < totalLessons)
            return empty;

        var productName = await dbContext.Products
            .AsNoTracking()
            .Where(c => c.Id == courseId && c.Type == ProductType.Course)
            .Select(c => c.Name)
            .FirstOrDefaultAsync();

        userProduct.CompletedAt = DateTime.UtcNow;
        var notices = await achievementProgressService.AddCourseCompletionsAsync(userContext.UserId, 1);
        await dbContext.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(productName))
            await noticeService.TryAddCourseCompletedNoticeAsync(userContext.UserId, productName);

        return notices;
    }

    private async Task EnsureEnrollmentForLearnLessonAsync(int userId, int lessonId)
    {
        var courseId = await dbContext.Lessons
            .AsNoTracking()
            .Where(l => l.Id == lessonId)
            .Select(l => l.Section.Chapter.CourseId)
            .FirstOrDefaultAsync();

        if (courseId == 0)
            throw new NotFoundException(ErrorCodes.Courses.LessonNotFound);

        if (!await dbContext.Products.AnyAsync(c => c.Id == courseId && c.Type == ProductType.Course))
            throw new NotFoundException(ErrorCodes.Courses.CourseNotFound);

        if (await IsEnrolledAsync(userId, courseId))
            return;

        dbContext.UserProducts.Add(new UserProduct
        {
            UserId = userId,
            ProductId = courseId,
            StudyMode = CourseStudyMode.Learn
        });

        await dbContext.SaveChangesAsync();
    }

    private async Task ValidateEnrollmentAsync(int userId, int? lessonId, int? courseId)
    {
        int courseIdToCheck;

        if (courseId.HasValue)
        {
            if (!await dbContext.Products.AnyAsync(c => c.Id == courseId.Value && c.Type == ProductType.Course))
                throw new NotFoundException(ErrorCodes.Courses.CourseNotFound);

            courseIdToCheck = courseId.Value;
        }
        else if (lessonId.HasValue)
        {
            var lesson = await dbContext.Lessons
                .Include(l => l.Section)
                    .ThenInclude(s => s.Chapter)
                .FirstOrDefaultAsync(l => l.Id == lessonId.Value)
                ?? throw new NotFoundException(ErrorCodes.Courses.LessonNotFound);

            courseIdToCheck = lesson.Section.Chapter.CourseId;
        }
        else
        {
            throw new HandledException(ErrorCodes.Courses.LessonIdOrCourseIdRequired);
        }

        var pathIdsForCourse = dbContext.StudyPathProducts
            .AsNoTracking()
            .Where(spc => spc.ProductId == courseIdToCheck)
            .Select(spc => spc.ParentProductId);

        var isEnrolled = await IsEnrolledAsync(userId, courseIdToCheck, pathIdsForCourse);

        if (!isEnrolled)
            throw new HandledException(ErrorCodes.Courses.UserNotEnrolledInCourse);
    }

    private Task<bool> IsEnrolledAsync(int userId, int courseId)
    {
        var pathIdsForCourse = dbContext.StudyPathProducts
            .AsNoTracking()
            .Where(spc => spc.ProductId == courseId)
            .Select(spc => spc.ParentProductId);

        return IsEnrolledAsync(userId, courseId, pathIdsForCourse);
    }

    private Task<bool> IsEnrolledAsync(int userId, int courseId, IQueryable<int> pathIdsForCourse)
        => dbContext.UserProducts
            .AnyAsync(up => up.UserId == userId && (
                (up.Product.Type == ProductType.Course && up.ProductId == courseId)
                || (up.Product.Type == ProductType.StudyPath && pathIdsForCourse.Contains(up.ProductId))));

    private async Task<List<StudyBlock>> GetLearnBlocksAsync(int targetLessonId)
    {
        var placements = await dbContext.LessonAtoms
            .Where(la => la.LessonId == targetLessonId)
            .OrderBy(la => la.Order)
            .Select(la => new { la.AtomId, la.Order, la.CmsGroupOrder })
            .ToListAsync();

        if (placements.Count == 0)
            throw new NotFoundException(ErrorCodes.Courses.NoAtomsInLesson);

        var atomIds = placements.Select(x => x.AtomId).ToArray();
        var blocks = await dbContext.StudyBlocks
            .Where(sb => atomIds.Contains(sb.AtomId) && sb.Mode == StudyBlockMode.Learn)
            .ToListAsync();

        var byAtom = placements.ToDictionary(x => x.AtomId);
        return blocks
            .OrderBy(b => byAtom[b.AtomId].CmsGroupOrder ?? byAtom[b.AtomId].Order)
            .ThenBy(b => byAtom[b.AtomId].CmsGroupOrder.HasValue && b.Type == StudyBlockType.Exercise)
            .ThenBy(b => byAtom[b.AtomId].Order)
            .ThenBy(b => b.Order)
            .ToList();
    }

    private async Task<(int CourseId, int LessonId)> ResolveCourseAndLessonForLearnAsync(
        int userId,
        int? lessonId,
        int? courseId)
    {
        if (courseId.HasValue)
        {
            var resolvedLessonId = lessonId ?? await GetActiveLessonIdAsync(userId, courseId.Value);
            return (courseId.Value, resolvedLessonId);
        }

        if (!lessonId.HasValue)
            throw new HandledException(ErrorCodes.Courses.LessonIdOrCourseIdRequired);

        var lesson = await dbContext.Lessons
            .AsNoTracking()
            .Include(l => l.Section)
            .ThenInclude(s => s.Chapter)
            .FirstOrDefaultAsync(l => l.Id == lessonId.Value)
            ?? throw new NotFoundException(ErrorCodes.Courses.LessonNotFound);

        return (lesson.Section.Chapter.CourseId, lesson.Id);
    }

    private async Task<List<StudyBlock>> GetReviewBlocksAsync(int userId, int? lessonId, int? courseId)
    {
        var today = DateTimeUtc.Today;

        var query = dbContext.UserAtomProgress
            .Where(p => p.UserId == userId && p.ItemState == LessonItemState.Review);

        var scopedAtomIds = await GetScopedAtomIdsAsync(lessonId, courseId);
        if (scopedAtomIds is not null)
            query = query.Where(p => scopedAtomIds.Contains(p.AtomId));

        // Primary: SRS-due atoms
        var dueAtomIds = await query
            .Where(p => p.DateToReview <= today)
            .Select(p => p.AtomId)
            .ToListAsync();

        // Fallback: randomly sample from all learned atoms if none are SRS-due
        if (dueAtomIds.Count == 0)
        {
            var allLearnedAtomIds = await query
                .Select(p => p.AtomId)
                .ToListAsync();

            var shuffled = allLearnedAtomIds.ToArray();
            Random.Shared.Shuffle(shuffled);
            dueAtomIds = shuffled.Take(MaxFallbackReviewAtoms).ToList();
        }

        if (dueAtomIds.Count == 0)
            return [];

        var blocks = await dbContext.StudyBlocks
            .Where(sb => dueAtomIds.Contains(sb.AtomId) && sb.Mode == StudyBlockMode.Review)
            .ToListAsync();

        var blocksArray = blocks.ToArray();
        Random.Shared.Shuffle(blocksArray);
        return [.. blocksArray];
    }

    private async Task<List<int>?> GetScopedAtomIdsAsync(int? lessonId, int? courseId)
    {
        if (lessonId.HasValue)
        {
            return await dbContext.LessonAtoms
                .Where(la => la.LessonId == lessonId.Value)
                .Select(la => la.AtomId)
                .ToListAsync();
        }

        if (courseId.HasValue)
        {
            return await dbContext.LessonAtoms
                .Where(la => la.Lesson.Section.Chapter.CourseId == courseId.Value)
                .Select(la => la.AtomId)
                .Distinct()
                .ToListAsync();
        }

        return null;
    }

    private async Task<int> GetActiveLessonIdAsync(int userId, int courseId)
    {
        var completedLessonIds = await dbContext.UserLessons
            .Where(ul => ul.UserId == userId && ul.IsCompleted)
            .Select(ul => ul.LessonId)
            .ToListAsync();

        var activeLesson = await dbContext.Lessons
            .Where(l => l.Section.Chapter.CourseId == courseId && !completedLessonIds.Contains(l.Id))
            .OrderByCourseStructure()
            .FirstOrDefaultAsync()
            ?? throw new HandledException(ErrorCodes.Courses.AllLessonsCompleted);

        return activeLesson.Id;
    }

    private static void UpdateUserProgress(UserAtomProgress progress, int rating)
    {
        const int maxRating = 100;
        const int qualityScale = 5;
        const int minQualityForProgress = 3;
        const int initialInterval = 1;
        const int secondInterval = 6;

        // Adapt SM-2 by mapping 0-100 ratings to a 0-5 quality scale used for interval/easiness updates.
        var responseQuality = (int)Math.Round((double)rating / maxRating * qualityScale);

        if (responseQuality < minQualityForProgress)
        {
            progress.Repetitions = 1;
            progress.Interval = initialInterval;
        }
        else
        {
            progress.Interval = progress.Repetitions switch
            {
                0 => initialInterval,
                1 => secondInterval,
                _ => (int)Math.Ceiling(progress.Interval * progress.Easiness),
            };
            progress.Repetitions++;
            progress.Easiness = SM2.ComputeEasinessFactor(progress.Easiness, responseQuality);
        }

        if (progress.ItemState == LessonItemState.New)
            progress.ItemState = LessonItemState.Review;

        progress.DateToReview = DateTimeUtc.Today.AddDays(progress.Interval);
    }
}

internal record CachedStudySession(int UserId, HashSet<int> AtomIds, StudyBlockMode Mode, int? CourseId, int? LessonId, DateTime StartedAt);
