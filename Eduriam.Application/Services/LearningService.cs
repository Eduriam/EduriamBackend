using AutoMapper;
using Eduriam.Application.Models;
using Eduriam.Application.Models.Exercises.Outbound;
using Eduriam.Application.Models.Lessons;
using Eduriam.Application.Options;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services;

public class LearningService(ICourseRepository courseRepository, ILessonRepository lessonRepository, ILessonItemRepository lessonItemRepository,
    IExerciseRepository exerciseRepository, IUserRepository userRepository, AppDbContenxt dbContext, IMapper mapper,
    IOptions<LearningOptions> configuration) : ILearningService
{
    private readonly LearningOptions _configuration = configuration.Value;

    public async Task<IEnumerable<GetExerciseModel>> GetStudySessionAsync(int courseId, SessionFilter filter)
    {
        var course = await courseRepository.GetByIdAsync(courseId) 
            ?? throw new InvalidIdException("Course does not exist.");

        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        List<GetExerciseModel> exerciseModels = new();

        // study specific lesson
        if (filter.LessonId != null)
        {
            if (!await lessonRepository.UserHasAccessAsync(filter.LessonId.Value))
                throw new AccessDeniedException("You have no access to this lesson.");

            // new
            var totalTimeNew = (int)(_configuration.SessionLengthMs * _configuration.TimeForNewItems);
            var itemsNew = await lessonItemRepository.GetNewInLessonOrderedAsync(filter.LessonId.Value);
            (var exercises, var time) = await GetExercisesForOrderedItemsAsync(itemsNew, totalTimeNew, true);
            exerciseModels = exercises.ToList();
            exerciseModels.ForEach(e =>
            {
                e.IsNew = true;
                e.LessonId = filter.LessonId.Value;
            });

            // to review
            var totalTimeReview = _configuration.SessionLengthMs - time;
            var itemsToReview = await lessonItemRepository.GetToReviewInLessonOrderedAsync(filter.LessonId.Value);
            exerciseModels.AddRange((await GetExercisesForOrderedItemsAsync(itemsToReview, totalTimeReview, false)).Item1);
        }
        // daily learning
        else
        {
            var totalTime = userRepository.GetCurrentUser().DailyGoalMs ?? _configuration.SessionLengthMs;
            var totalTimeNew = (int)(totalTime * _configuration.TimeForNewItems);
            var lessonId = await courseRepository.GetActiveLessonIdAsync(courseId);
            var itemsNew = await lessonItemRepository.GetNewInLessonOrderedAsync(lessonId);
            (var exercises, var time) = await GetExercisesForOrderedItemsAsync(itemsNew, totalTimeNew, true);
            exerciseModels = exercises.ToList();
            exerciseModels.ForEach(e =>
            {
                e.IsNew = true;
                e.LessonId = lessonId;
            });

            // review
            var totalTimeReview = totalTime - time;
            var itemsToReview = await lessonItemRepository.GetOverdueToReviewInCourseOrderedAsync(courseId);
            exerciseModels.AddRange((await GetExercisesForOrderedItemsAsync(itemsToReview, totalTimeReview, false)).Item1);
        }

        var exerciseModelsArray = exerciseModels.ToArray();
        Random.Shared.Shuffle(exerciseModelsArray);
        return exerciseModels;
    }

    private int GetNumberOfExercises(LessonItem item, bool isNew)
    {
        var enumName = Enum.GetName(typeof(LessonType), item.Type) 
            ?? throw new MyBadException(null);

        var typeStr = enumName + (isNew ? "_NEW" : "_REVIEW");

        return _configuration.ExercisesInSession.TryGetValue(typeStr, out var value)
            ? value
            : throw new MyBadException("Lesson item type not found in config.");
    }

    private async Task<(IEnumerable<GetExerciseModel>, int)> GetExercisesForOrderedItemsAsync(IEnumerable<LessonItem> itemsAll, int limitTime, bool isNew)
    {
        List<GetExerciseModel> exercisesAll = new();
        var totalTime = 0;

        foreach (var item in itemsAll)
        {
            List<Exercise> exercises = new();
            var progress = await lessonItemRepository.GetUserLessonItemAsync(item.Id);

            // learning steps defined
            if (item.LearningSteps.Count > 0)
            {
                var step = item.LearningSteps
                    .OrderBy(ls => ls.ToInterval)
                    .FirstOrDefault(ls => ls.ToInterval >= progress.Interval);

                if (step != null)
                {
                    exercises.AddRange(await exerciseRepository.GetFromStepAsync(step.Id));
                }
                else
                {
                    var numberOfExercises = GetNumberOfExercises(item, isNew);
                    exercises.AddRange(await exerciseRepository.GetRandomFromItemAsync(item.Id, numberOfExercises));
                }
            }
            else
            {
                var numberOfExercises = GetNumberOfExercises(item, isNew);
                exercises.AddRange(await exerciseRepository.GetRandomFromItemAsync(item.Id, numberOfExercises));
            }

            var itemTime = exercises.Sum(exercise => exercise.EstimatedTimeMs);
            
            if (totalTime + itemTime > limitTime)
                break;

            totalTime += itemTime;

            var exerciseModels = mapper.Map<IEnumerable<Exercise>, List<GetExerciseModel>>(exercises);
            foreach (var exercise in exerciseModels)
            {
                exercise.LessonItemType = item.Type;
            }

            exercisesAll.AddRange(exerciseModels);
        }

        return (exercisesAll, totalTime);
    }

    public async Task<PostSessionRespModel> PostStudySessionResultsAsync(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId)
    {
        var userCourse = await courseRepository.GetUserCourseAsync(courseId);
        var itemResults = exerciseAnswers.GroupBy(x => x.LessonItemId)
            .Select(g => new
            {
                lessonItemId = g.Key,
                averageRating = g.Average(x => x.AnswerRating)
            });

        foreach (var itemResult in itemResults)
        {
            var userLessonItem = await lessonItemRepository.GetUserLessonItemAsync(itemResult.lessonItemId);
            
            if (userLessonItem.ItemState == LessonItemState.New)
            {
                var userLessons = await lessonItemRepository.GetUserLessonsAsync(itemResult.lessonItemId);
                foreach (var userLesson in userLessons)
                {
                    if (userLesson.Lesson.CourseId != courseId)
                        throw new CourseMismatchException("Lesson item does not belong to this course.");
                    
                    if (++userLesson.ItemsDone >= userLesson.Lesson.ItemsTotal)
                    {
                        userLesson.IsLearned = true;
                    }
                }
            }
            UpdateUserProgress(userLessonItem, itemResult.averageRating);
        }

        var user = userRepository.GetCurrentUser();
        var coins = exerciseAnswers.Count() * _configuration.CoinsForExercise;
        user.Balance += coins;
        var xp = exerciseAnswers.Count() * _configuration.XpForExercise;
        user.Xp += xp;
        UpdateUserLevel(user);
        await UpdateUserStatsAsync(user.Id, exerciseAnswers.Count());

        // last session was before yesterday
        if (user.LastSessionDate == null || user.LastSessionDate < DateTime.Today.AddDays(-1))
        {
            user.Streak = 1;
        }
        else
        {
            user.Streak++;
        }
        
        user.LastSessionDate = DateTime.Today;
        await dbContext.SaveChangesAsync();
        
        return new PostSessionRespModel { Reward = coins };
    }

    private static void UpdateUserProgress(UserLessonItem progress, double averageRating)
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
        {
            progress.ItemState = LessonItemState.Review;
        }
        
        progress.DateToReview = DateTime.Today.AddDays(progress.Interval);
    }

    private void UpdateUserLevel(User user)
    {
        for (var i = 0; i < _configuration.LevelThresholds.Count; i++)
        {
            if (user.Xp < _configuration.LevelThresholds[i])
            {
                user.Level = i + 1;
                return;
            }
        }
    }

    private async Task UpdateUserStatsAsync(int userId, int exerciseCount)
    {
        var user = await userRepository.GetUserWithStatsAsync(userId);
        var todayStats = user.LearningStats.FirstOrDefault(ls => ls.Date.Date == DateTime.Today);
        
        if (todayStats != null)
        {
            todayStats.Points += exerciseCount;
        }
        else
        {
            user.LearningStats.Add(new LearningStat { Date = DateTime.Today, Points = exerciseCount });
        }
    }

    public async Task<IEnumerable<GetMapLessonModel>> GetStudyMapAsync(int courseId, StudyMapFilter filter)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lessons = await lessonRepository.GetBuiltInLessonsFromCourseOrderedAsync(courseId, filter);
        var lessonModels = mapper.Map<IEnumerable<Lesson>, List<GetMapLessonModel>>(lessons);
        
        try
        {
            var activeLessonId = await courseRepository.GetActiveLessonIdAsync(courseId);
            foreach (var lessonModel in lessonModels)
            {
                if (lessonModel.Id == activeLessonId)
                    lessonModel.IsActive = true;
            }
            return lessonModels;
        }
        catch (MyBadException)
        {
            return lessonModels;
        }
    }

    public async Task ChangeSelectedLessonAsync(int courseId, int lessonId)
    {
        if (!await courseRepository.IsEnrolledAsync(courseId))
            throw new UserNotInCourseException();

        var lesson = await lessonRepository.GetByIdAsync(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        if (lesson.CourseId != courseId || lesson.IsCustom)
            throw new CourseMismatchException("The lesson does not belong to this course.");

        var userCourse = await courseRepository.GetUserCourseAsync(courseId);
        userCourse.SelectedLesson = lesson;
        await dbContext.SaveChangesAsync();
    }
}
