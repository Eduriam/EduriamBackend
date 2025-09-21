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

public class LearningService : ILearningService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ILessonRepository _lessonRepository;
    private readonly ILessonItemRepository _lessonItemRepository;
    private readonly IExerciseRepository _exerciseRepository;
    private readonly IUserRepository _userRepository;
    private readonly AppDbContenxt _dbContext;
    private readonly IMapper _mapper;
    private readonly LearningOptions _configuration;

    public LearningService(ICourseRepository courseRepository, ILessonRepository lessonRepository, ILessonItemRepository lessonItemRepository, IExerciseRepository exerciseRepository, IUserRepository userRepository, AppDbContenxt dbContext, IMapper mapper, IOptions<LearningOptions> configuration)
    {
        _courseRepository = courseRepository;
        _lessonRepository = lessonRepository;
        _lessonItemRepository = lessonItemRepository;
        _exerciseRepository = exerciseRepository;
        _userRepository = userRepository;
        _dbContext = dbContext;
        _mapper = mapper;
        _configuration = configuration.Value;
    }


    public async Task<IEnumerable<GetExerciseModel>> GetStudySession(int courseId, SessionFilter filter)
    {
        var course = await _courseRepository.GetById(courseId);
        if (course != null)
        {
            if (await _courseRepository.IsEnrolled(courseId))
            {
                List<GetExerciseModel> exerciseModels = new();
                // study specific lesson
                if (filter.LessonId != null)
                {
                    if (await _lessonRepository.UserHasAccess(filter.LessonId.Value))
                    {
                        // new
                        var totalTimeNew = (int)(_configuration.SessionLengthMs * _configuration.TimeForNewItems);
                        var itemsNew = await _lessonItemRepository.GetNewInLessonOrdered(filter.LessonId.Value);
                        (IEnumerable<GetExerciseModel> exercises, int time) res = await GetExercisesForOrderedItems(itemsNew, totalTimeNew, true);
                        exerciseModels = res.exercises.ToList();
                        exerciseModels.ForEach(e =>
                        {
                            e.IsNew = true;
                            e.LessonId = filter.LessonId.Value;
                        });

                        // to review
                        var totalTimeReview = _configuration.SessionLengthMs - res.time;
                        var itemsToReview = await _lessonItemRepository.GetToReviewInLessonOrdered(filter.LessonId.Value);
                        exerciseModels.AddRange((await GetExercisesForOrderedItems(itemsToReview, totalTimeReview, false)).Item1);
                    }
                    else throw new AccessDeniedException("You have no access to this lesson.");

                }

                // daily learning
                else
                {
                    var totalTime = _userRepository.GetCurrentUser().DailyGoalMs;
                    totalTime ??= _configuration.SessionLengthMs;
                    var totalTimeNew = (int)(totalTime * _configuration.TimeForNewItems);
                    var lessonId = await _courseRepository.GetActiveLessonId(courseId);
                    var itemsNew = await _lessonItemRepository.GetNewInLessonOrdered(lessonId);
                    (IEnumerable<GetExerciseModel> exercises, int time) res = await GetExercisesForOrderedItems(itemsNew, totalTimeNew, true);
                    exerciseModels = res.exercises.ToList();
                    exerciseModels.ForEach(e =>
                    {
                        e.IsNew = true;
                        e.LessonId = lessonId;
                    });

                    // review
                    var totalTimeReview = totalTime.Value - res.time;
                    var itemsToReview = await _lessonItemRepository.GetOverdueToReviewInCourseOrdered(courseId);
                    exerciseModels.AddRange((await GetExercisesForOrderedItems(itemsToReview, totalTimeReview, false)).Item1);
                }

                exerciseModels.Shuffle();
                return exerciseModels;
            }
            else throw new UserNotInCourseException();

        }
        else throw new InvalidIDException("Course does not exist.");
    }

    private int GetNumberOfExercises(LessonItem item, bool isNew)
    {
        var typeStr = "";

        var itemType = item.Type;
        var enumName = Enum.GetName(typeof(LessonType), itemType);
        if (enumName != null)
        {
            typeStr = enumName;
        }
        else throw new MyBadException(null);

        if (isNew)
        {
            typeStr += "_NEW";
        }
        else
        {
            typeStr += "_REVIEW";
        }
        var settingsValues = _configuration.ExercisesInSession;

        if (settingsValues.ContainsKey(typeStr))
        {
            return settingsValues[typeStr];
        }
        else throw new MyBadException("Lesson item type not found in config.");
    }

    private async Task<(IEnumerable<GetExerciseModel>, int)> GetExercisesForOrderedItems(IEnumerable<LessonItem> itemsAll, int limitTime, bool isNew)
    {
        List<GetExerciseModel> exercisesAll = new();
        int totalTime = 0;
        foreach (var item in itemsAll)
        {
            List<Exercise> exercises = new();
            var progress = await _lessonItemRepository.GetUserLessonItem(item.Id);
            // learning steps defined
            if (item.LearningSteps.Count > 0)
            {
                var step = item.LearningSteps.OrderBy(ls => ls.ToInterval).FirstOrDefault(ls => ls.ToInterval >= progress.Interval);
                if (step != null)
                {
                    exercises.AddRange(await _exerciseRepository.GetFromStep(step.Id));
                }
                else
                {
                    var numberOfExercises = GetNumberOfExercises(item, isNew);
                    exercises.AddRange(await _exerciseRepository.GetRandomFromItem(item.Id, numberOfExercises));
                }
            }

            else
            {
                var numberOfExercises = GetNumberOfExercises(item, isNew);
                exercises.AddRange(await _exerciseRepository.GetRandomFromItem(item.Id, numberOfExercises));
            }

            int itemTime = 0;
            foreach (var exercise in exercises)
            {
                itemTime += exercise.EstimatedTimeMs;
            }
            if (totalTime + itemTime > limitTime)
            {
                break;
            }
            totalTime += itemTime;

            var exerciseModels = _mapper.Map<IEnumerable<Exercise>, List<GetExerciseModel>>(exercises);
            foreach (var exercise in exerciseModels)
            {
                exercise.LessonItemType = item.Type;
            }

            exercisesAll.AddRange(exerciseModels);

        }
        return (exercisesAll, totalTime);
    }

    public async Task<PostSessionRespModel> PostStudySessionResults(IEnumerable<ExerciseAnswerModel> exerciseAnswers, int courseId)
    {
        var userCourse = await _courseRepository.GetUserCourse(courseId);
        var itemResults = exerciseAnswers.GroupBy(x => x.LessonItemId)
                      .Select(g => new
                      {
                          lessonItemId = g.Key,
                          averageRating = g.Average(x => x.AnswerRating)
                      });
        foreach (var itemResult in itemResults)
        {
            var userLessonItem = await _lessonItemRepository.GetUserLessonItem(itemResult.lessonItemId);
            if (userLessonItem.ItemState == LessonItemState.New)
            {
                var userLessons = await _lessonItemRepository.GetUserLessons(itemResult.lessonItemId);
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

        var user = _userRepository.GetCurrentUser();
        var coins = exerciseAnswers.Count() * _configuration.CoinsForExercise;
        user.Balance += coins;
        var xp = exerciseAnswers.Count() * _configuration.XpForExercise;
        user.Xp += xp;
        UpdateUserLevel(user);
        await UpdateUserStats(user.Id, exerciseAnswers.Count());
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
        _dbContext.SaveChanges();
        return new PostSessionRespModel { Reward = coins };

    }

    private void UpdateUserProgress(UserLessonItem progress, double averageRating)
    {
        var responseQuality = (int)Math.Round(averageRating / 20.0);
        if (responseQuality < 3)
        {
            progress.Repetitions = 1;
            progress.Interval = 1;
        }
        else
        {
            switch (progress.Repetitions)
            {
                case 0:
                    progress.Interval = 1; break;
                case 1:
                    progress.Interval = 6; break;
                default:
                    progress.Interval = (int)Math.Ceiling(progress.Interval * progress.Easiness); break;
            }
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

    private async Task UpdateUserStats(int userId, int exerciseCount)
    {
        var user = await _userRepository.GetUserWithStats(userId);
        var todayStats = user.LearningStats.Where(ls => ls.Date.Date == DateTime.Today).FirstOrDefault();
        if (todayStats != null)
        {
            todayStats.Points += exerciseCount;
        }
        else
        {
            user.LearningStats.Add(new LearningStat { Date = DateTime.Today, Points = exerciseCount });
        }


    }

    public async Task<IEnumerable<GetMapLessonModel>> GetStudyMap(int courseId, StudyMapFilter filter)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var lessons = await _lessonRepository.GetBuiltInLessonsFromCourseOrdered(courseId, filter);
            var lessonModels = _mapper.Map<IEnumerable<Lesson>, List<GetMapLessonModel>>(lessons);
            try
            {
                var activeLessonId = await _courseRepository.GetActiveLessonId(courseId);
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
        else throw new UserNotInCourseException();
    }

    public async Task ChangeSelectedLesson(int courseId, int lessonId)
    {
        if (await _courseRepository.IsEnrolled(courseId))
        {
            var lesson = await _lessonRepository.GetById(lessonId);
            if (lesson != null)
            {
                if (lesson.CourseId == courseId && !lesson.IsCustom)
                {
                    var userCourse = await _courseRepository.GetUserCourse(courseId);
                    userCourse.SelectedLesson = lesson;
                    _dbContext.SaveChanges();
                    
                }
                else throw new CourseMismatchException("The lesson does not belong to this course.");
            }
            else throw new InvalidIDException("Lesson does not exist.");

        }
        else throw new UserNotInCourseException();
    }
}

static class SM2
{
    public static double ComputeEF(double oldEF, int responseQuality)
    {
        var newEF = oldEF + (0.1 - (5.0 - responseQuality) * (0.08 + (5.0 - responseQuality) * 0.02));
        return newEF >= 1.3 ? newEF : 1.3;
    }
}

static class Shuffler
{
    private static readonly Random rng = new();

    public static void Shuffle<T>(this IList<T> list)
    {
        var n = list.Count;
        while (n > 1)
        {
            n--;
            var k = rng.Next(n + 1);
            var value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}
