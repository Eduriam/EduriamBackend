using System.Text.Json;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;

namespace Eduriam.Application.Services.Implementations;

public class StudySessionService(
    AppDbContext dbContext,
    ICurrentUserContext userContext,
    IDistributedCache cache) : IStudySessionService
{
    private const string SessionCachePrefix = "study-session:";
    private const int MaxFallbackReviewAtoms = 10;
    private static readonly TimeSpan SessionExpiration = TimeSpan.FromHours(2);

    public async Task<StudySessionModel> CreateStudySessionAsync(StudySessionCreateModel model)
    {
        await ValidateEnrollmentAsync(userContext.UserId, model.LessonId, model.CourseId);

        var blocks = model.Mode!.Value switch
        {
            StudyBlockMode.Learn => await GetLearnBlocksAsync(userContext.UserId, model.LessonId, model.CourseId),
            StudyBlockMode.Review => await GetReviewBlocksAsync(userContext.UserId, model.LessonId, model.CourseId),
            _ => throw new HandledException("Invalid study session mode.")
        };

        var sessionId = Guid.NewGuid();
        var atomIds = blocks.Select(b => b.AtomId).Distinct().ToHashSet();

        var cachedSession = new CachedStudySession(userContext.UserId, atomIds);
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = SessionExpiration
        };
        await cache.SetStringAsync(
            SessionCachePrefix + sessionId,
            JsonSerializer.Serialize(cachedSession),
            cacheOptions);

        return new StudySessionModel
        {
            Id = sessionId,
            StudyBlocks = blocks.Select(b => new StudySessionBlockModel
            {
                Id = b.Id,
                Type = b.Type,
                Mode = b.Mode,
                Content = b.Content,
                AtomId = b.AtomId
            }).ToList()
        };
    }

    public async Task SubmitStudySessionResultsAsync(Guid sessionId, StudySessionResultCreateModel model)
    {
        var sessionJson = await cache.GetStringAsync(SessionCachePrefix + sessionId);
        if (sessionJson is null)
            throw new NotFoundException("Study session not found or has expired.");

        var cachedSession = JsonSerializer.Deserialize<CachedStudySession>(sessionJson)
            ?? throw new NotFoundException("Study session not found or has expired.");

        if (cachedSession.UserId != userContext.UserId)
            throw new ForbiddenException("This study session does not belong to the current user.");

        foreach (var atomProgress in model.AtomProgress)
        {
            var progress = await dbContext.UserAtomProgress
                .FirstOrDefaultAsync(p => p.UserId == userContext.UserId && p.AtomId == atomProgress.AtomId!.Value);

            if (progress is null)
            {
                progress = new UserAtomProgress
                {
                    UserId = userContext.UserId,
                    AtomId = atomProgress.AtomId!.Value,
                    Repetitions = 0,
                    Interval = 0,
                    Easiness = 2.5,
                    ItemState = LessonItemState.New
                };
                dbContext.UserAtomProgress.Add(progress);
            }

            UpdateUserProgress(progress, atomProgress.Rating!.Value);
        }

        await cache.RemoveAsync(SessionCachePrefix + sessionId);
        await dbContext.SaveChangesAsync();
    }

    private async Task ValidateEnrollmentAsync(int userId, int? lessonId, int? courseId)
    {
        int courseIdToCheck;

        if (courseId.HasValue)
        {
            if (!await dbContext.Courses.AnyAsync(c => c.Id == courseId.Value))
                throw new NotFoundException("Course not found.");

            courseIdToCheck = courseId.Value;
        }
        else if (lessonId.HasValue)
        {
            var lesson = await dbContext.Lessons
                .Include(l => l.Section)
                    .ThenInclude(s => s.Chapter)
                .FirstOrDefaultAsync(l => l.Id == lessonId.Value)
                ?? throw new NotFoundException("Lesson not found.");

            courseIdToCheck = lesson.Section.Chapter.CourseId;
        }
        else
        {
            throw new HandledException("At least one of LessonId or CourseId must be provided.");
        }

        var isEnrolled = await dbContext.UserCourses
            .AnyAsync(uc => uc.UserId == userId && uc.CourseId == courseIdToCheck);

        if (!isEnrolled)
            throw new HandledException("User is not enrolled in this course.");
    }

    private async Task<List<StudyBlock>> GetLearnBlocksAsync(int userId, int? lessonId, int? courseId)
    {
        var targetLessonId = lessonId ?? await GetActiveLessonIdAsync(userId, courseId!.Value);

        var atomIds = await dbContext.LessonAtoms
            .Where(la => la.LessonId == targetLessonId)
            .OrderBy(la => la.Order)
            .Select(la => la.AtomId)
            .ToListAsync();

        if (atomIds.Count == 0)
            throw new NotFoundException("No atoms found in this lesson.");

        var blocks = await dbContext.StudyBlocks
            .Where(sb => atomIds.Contains(sb.AtomId) && sb.Mode == StudyBlockMode.Learn)
            .ToListAsync();

        var atomOrderMap = atomIds
            .Select((id, index) => (id, index))
            .ToDictionary(x => x.id, x => x.index);

        return blocks
            .OrderBy(b => atomOrderMap.GetValueOrDefault(b.AtomId))
            .ThenBy(b => b.Order)
            .ToList();
    }

    private async Task<List<StudyBlock>> GetReviewBlocksAsync(int userId, int? lessonId, int? courseId)
    {
        var today = DateTime.Today;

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
            .Where(l => l.Section.Chapter.CourseId == courseId)
            .Where(l => !completedLessonIds.Contains(l.Id))
            .OrderBy(l => l.Section.Chapter.Order)
            .ThenBy(l => l.Section.Order)
            .ThenBy(l => l.Order)
            .FirstOrDefaultAsync()
            ?? throw new HandledException("All lessons in this course have been completed.");

        return activeLesson.Id;
    }

    private static void UpdateUserProgress(UserAtomProgress progress, int rating)
    {
        const int maxRating = 100;
        const int qualityScale = 5;
        const int minQualityForProgress = 3;
        const int initialInterval = 1;
        const int secondInterval = 6;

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

        progress.DateToReview = DateTime.Today.AddDays(progress.Interval);
    }
}

internal record CachedStudySession(int UserId, HashSet<int> AtomIds);
