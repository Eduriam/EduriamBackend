using AutoMapper;
using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services.Implementations;

public class LearningService(AppDbContext dbContext, ICurrentUserContext userContext, IMapper mapper,
    IOptions<LearningOptions> configuration) : ILearningService
{
    private readonly LearningOptions _configuration = configuration.Value;

    public async Task<IEnumerable<GetExerciseModel>> GetStudySessionAsync(int courseId, SessionFilter filter)
    {
        if (await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseId) is null)
        {
            throw new InvalidIdException("Course does not exist.");
        }

        var isEnrolled = await dbContext.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.UserCourses)
            .AnyAsync(uc => uc.UserId == userContext.UserId);

        if (!isEnrolled)
            throw new UserNotInCourseException();

        List<GetExerciseModel> exerciseModels;

        // study specific lesson
        if (filter.LessonId != null)
        {
            // new
            var totalTimeNew = (int)(_configuration.SessionLengthMs * _configuration.TimeForNewItems);
            var itemsNew = await GetNewInLessonOrderedAsync(filter.LessonId.Value);
            (var exercises, var time) = await GetExercisesForOrderedItemsAsync(itemsNew, totalTimeNew, true);
            exerciseModels = exercises.ToList();
            exerciseModels.ForEach(e =>
            {
                e.IsNew = true;
                e.LessonId = filter.LessonId.Value;
            });

            // to review
            var totalTimeReview = _configuration.SessionLengthMs - time;
            var itemsToReview = Enumerable.Empty<Atom>();
            exerciseModels.AddRange((await GetExercisesForOrderedItemsAsync(itemsToReview, totalTimeReview, false)).Item1);
        }
        // daily learning
        else
        {
            var currentUser = await dbContext.Users.FirstAsync(u => u.Id == userContext.UserId);
            var totalTime = currentUser.DailyGoalMs ?? _configuration.SessionLengthMs;
            var totalTimeNew = (int)(totalTime * _configuration.TimeForNewItems);
            var lessonId = await GetActiveLessonIdAsync(courseId);
            var itemsNew = await GetNewInLessonOrderedAsync(lessonId);
            (var exercises, var time) = await GetExercisesForOrderedItemsAsync(itemsNew, totalTimeNew, true);
            exerciseModels = exercises.ToList();
            exerciseModels.ForEach(e =>
            {
                e.IsNew = true;
                e.LessonId = lessonId;
            });

            // review
            var totalTimeReview = totalTime - time;
            var itemsToReview = Enumerable.Empty<Atom>();
            exerciseModels.AddRange((await GetExercisesForOrderedItemsAsync(itemsToReview, totalTimeReview, false)).Item1);
        }

        var exerciseModelsArray = exerciseModels.ToArray();
        Random.Shared.Shuffle(exerciseModelsArray);
        return exerciseModels;
    }

    private int GetNumberOfExercises(bool isNew)
    {
        var typeStr = isNew ? "_NEW" : "_REVIEW";

        return _configuration.ExercisesInSession.TryGetValue(typeStr, out var value)
            ? value
            : throw new MyBadException("Lesson item type not found in config.");
    }

    private async Task<(IEnumerable<GetExerciseModel>, int)> GetExercisesForOrderedItemsAsync(IEnumerable<Atom> itemsAll, int limitTime, bool isNew)
    {
        List<GetExerciseModel> exercisesAll = new();
        var totalTime = 0;

        foreach (var item in itemsAll)
        {
            List<Exercise> exercises = new();
            var progress = await dbContext.UserAtomProgress
                .FirstOrDefaultAsync(ul => ul.UserId == userContext.UserId && ul.AtomId == item.Id)
                    ?? throw new InvalidIdException("Lesson item does not exist.");

            var numberOfExercises = GetNumberOfExercises(isNew);

            var itemTime = exercises.Sum(exercise => exercise.EstimatedTimeMs);
            
            if (totalTime + itemTime > limitTime)
                break;

            totalTime += itemTime;

            var exerciseModels = mapper.Map<IEnumerable<Exercise>, List<GetExerciseModel>>(exercises);

            exercisesAll.AddRange(exerciseModels);
        }

        return (exercisesAll, totalTime);
    }

    public async Task<PostSessionRespModel> PostStudySessionResultsAsync(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId)
    {
        var userCourse = await dbContext.UserCourses.Include(uc => uc.SelectedLesson)
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.UserId == userContext.UserId)
                ?? throw new InvalidIdException("Course does not exist.");

        var itemResults = exerciseAnswers.GroupBy(x => x.LessonItemId)
            .Select(g => new
            {
                lessonItemId = g.Key,
                averageRating = g.Average(x => x.AnswerRating)
            });

        foreach (var itemResult in itemResults)
        {
            var userLessonItem = await dbContext.UserAtomProgress
                .FirstOrDefaultAsync(ul => ul.UserId == userContext.UserId && ul.AtomId == itemResult.lessonItemId)
                    ?? throw new InvalidIdException("Lesson item does not exist.");
            
            UpdateUserProgress(userLessonItem, itemResult.averageRating);
        }

        var user = await dbContext.Users.FirstAsync(u => u.Id == userContext.UserId);
        var coins = exerciseAnswers.Count() * _configuration.CoinsForExercise;
        user.Balance += coins;
        var xp = exerciseAnswers.Count() * _configuration.XpForExercise;
        user.Xp += xp;
        UpdateUserLevel(user);
        await UpdateUserStatsAsync(user.Id, exerciseAnswers.Count());

        // last session was before yesterday
        if (user.LastSessionDate == null || user.LastSessionDate < DateTime.Today.AddDays(-1))
            user.Streak = 1;
        else
            user.Streak++;
        
        user.LastSessionDate = DateTime.Today;
        await dbContext.SaveChangesAsync();
        
        return new PostSessionRespModel { Reward = coins };
    }

    private static void UpdateUserProgress(UserAtomProgress progress, double averageRating)
    {
        var responseQuality = (int)Math.Round(averageRating / 20.0);
        
        if (responseQuality < 3)
        {
            progress.Repetitions = 1;
            progress.Interval = 1;
        }
        else
        {
            progress.Interval = progress.Repetitions switch
            {
                0 => 1,
                1 => 6,
                _ => (int)Math.Ceiling(progress.Interval * progress.Easiness),
            };
            progress.Repetitions++;
            progress.Easiness = SM2.ComputeEF(progress.Easiness, responseQuality);
        }

        if (progress.ItemState == LessonItemState.New)
            progress.ItemState = LessonItemState.Review;
        
        progress.DateToReview = DateTime.Today.AddDays(progress.Interval);
    }

    private void UpdateUserLevel(User user)
    {
        for (var i = 0; i < _configuration.LevelThresholds.Count; i++)
            if (user.Xp < _configuration.LevelThresholds[i])
            {
                user.Level = i + 1;
                return;
            }
    }

    private async Task UpdateUserStatsAsync(int userId, int exerciseCount)
    {
        var weekAgo = DateTime.Today.AddDays(-7);
        var user = await dbContext.Users
            .Include(u => u.LearningStats.Where(ls => ls.Date > weekAgo))
            .FirstOrDefaultAsync(e => e.Id == userId);

        var todayStats = user.LearningStats.FirstOrDefault(ls => ls.Date.Date == DateTime.Today);
        
        if (todayStats != null)
            todayStats.Points += exerciseCount;
        else
            user.LearningStats.Add(new LearningStatistics { Date = DateTime.Today, Points = exerciseCount });
    }

    public async Task<IEnumerable<GetMapLessonModel>> GetStudyMapAsync(int courseId, StudyMapFilter filter)
    {
        var isEnrolled = await dbContext.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.UserCourses)
            .AnyAsync(uc => uc.UserId == userContext.UserId);

        if (!isEnrolled)
            throw new UserNotInCourseException();

        var lessons = await dbContext.UserLessons
            .Where(ul => ul.UserId == userContext.UserId)
            .Select(ul => ul.Lesson)
            .Where(l => l.CourseId == courseId)
            .ToListAsync();

        if (filter.Page != null && filter.Page > 0 && filter.Limit != null && filter.Limit > 0)
        {
            var skip = (filter.Page.Value - 1) * filter.Limit.Value;
            lessons = lessons
                .Skip(skip)
                .Take(filter.Limit.Value)
                .ToList();
        }

        var lessonModels = mapper.Map<IEnumerable<Lesson>, List<GetMapLessonModel>>(lessons);
        
        try
        {
            var activeLessonId = await GetActiveLessonIdAsync(courseId);
            foreach (var lessonModel in lessonModels)
                if (lessonModel.Id == activeLessonId)
                    lessonModel.IsActive = true;
            return lessonModels;
        }
        catch (MyBadException)
        {
            return lessonModels;
        }
    }

    public async Task ChangeSelectedLessonAsync(int courseId, int lessonId)
    {
        var isEnrolled = await dbContext.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.UserCourses)
            .AnyAsync(uc => uc.UserId == userContext.UserId);

        if (!isEnrolled)
            throw new UserNotInCourseException();

        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");

        var userCourse = await dbContext.UserCourses.Include(uc => uc.SelectedLesson)
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.UserId == userContext.UserId)
                ?? throw new InvalidIdException("Course does not exist.");

        userCourse.SelectedLesson = lesson;
        await dbContext.SaveChangesAsync();
    }

    private async Task<IEnumerable<Atom>> GetNewInLessonOrderedAsync(int lessonId)
    {
        _ = await dbContext.Lessons
            .FirstOrDefaultAsync(l => l.Id == lessonId) ?? throw new InvalidIdException("Lesson does not exist.");

        var items = await dbContext.Atoms
            .Distinct()
            .ToListAsync();

        List<Atom> res = new();

        foreach (var item in items)
        {
            res.Add(await dbContext.Atoms
                .FirstAsync(li => li.Id == item.Id));
        }

        return res.ToList();
    }

    private async Task<int> GetActiveLessonIdAsync(int courseId)
    {
        var userId = userContext.UserId;
        var userCourse = await dbContext.UserCourses.Include(uc => uc.SelectedLesson)
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.UserId == userId)
                ?? throw new InvalidIdException("Course does not exist.");

        var lessons = await dbContext.Lessons
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.Order)
            .ToListAsync();

        var startPosition = -1;
        if (userCourse.SelectedLesson != null)
        {
            startPosition = lessons.Select((value, idx) => new { Value = value, Index = idx })
                .FirstOrDefault(l => l.Value.Id == userCourse.SelectedLessonId)?.Index ?? -1;
        }
        lessons = lessons.Skip(startPosition).ToList();

        var visibleUnlearnedLessons = await dbContext.UserLessons
            .Where(ul => ul.UserId == userId && !ul.IsCompleted)
            .Select(ul => ul.Lesson)
            .Where(l => l.CourseId == courseId)
            .ToListAsync();

        var availableLessons = lessons.Intersect(visibleUnlearnedLessons)
            .ToList();

        availableLessons = availableLessons.OrderBy(l => l.Order)
            .ToList();

        var currentLesson = availableLessons.FirstOrDefault()
            ?? throw new MyBadException("No visible lesson on the study map was found.");

        return currentLesson.Id;
    }
}
