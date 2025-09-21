using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;


public class CourseRepository : RepositoryBase<Course>, ICourseRepository
{
    private readonly IRoleGuard _roleGuard;

    public CourseRepository(AppDbContenxt _dataContext, IRoleGuard roleGuard) : base(_dataContext)
    {
        _roleGuard = roleGuard;
    }

    private async Task<Course?> GetWithTopics(int courseId)
    {
        return await dataContext.Set<Course>().Include(c => c.Topics).FirstOrDefaultAsync(e => e.Id == courseId);
    }

    private async Task<Course?> GetWithUsers(int courseId)
    {
        return await dataContext.Set<Course>().Include(c => c.Users).FirstOrDefaultAsync(e => e.Id == courseId);
    }

    public async Task<IEnumerable<Course>> FindByFilter(CourseFilter filter)
    {
        if (filter.Language1 != null && filter.Language2 != null)
            return await FindByCondition(c => c.Language1 == filter.Language1 && c.Language2 == filter.Language2);
        if (filter.Language1 != null)
            return await FindByCondition(c => c.Language1 == filter.Language1);
        if (filter.Language2 != null)
            return await FindByCondition(c => c.Language2 == filter.Language2);

        return await GetAll();

    }

    public async Task<IEnumerable<Course>> GetOwn()
    {
        return await FindByCondition(c => c.Users.Contains(_roleGuard.user));

    }

    public async Task<Course?> GetWithFeaturedTopics(int courseId)
    {
        return await dataContext.Set<Course>().Include(c => c.Topics.Where(t => t.IsFeatured)).FirstOrDefaultAsync(e => e.Id == courseId);
    }

    public async Task<Course> AddUser(int courseId)
    {
        var course = await GetWithUsers(courseId);
        if (course != null)
        {
            if (!course.Users.Contains(_roleGuard.user))
                course.Users.Add(_roleGuard.user);
            return course;

        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task<bool> IsEnrolled(int courseId)
    {
        var course = await GetWithUsers(courseId);
        if (course != null)
        {
            return course.Users.Contains(_roleGuard.user);
        }
        else throw new InvalidIDException("Course does not exist.");
    }
    public async Task AddTopic(int courseId, Topic topic)
    {
        var course = await GetWithTopics(courseId);
        if (course != null)
        {
            if (!course.Topics.Contains(topic))
            {
                course.Topics.Add(topic);
            }

        }
        else throw new InvalidIDException("Course does not exist.");
    }
    public async Task<IEnumerable<Topic>> GetTopics(int courseId, TopicFilter filter)
    {
        var course = await GetWithTopics(courseId);
        if (course != null)
        {
            var topics = course.Topics;

            if (filter.IsFeatured != null && filter.Category != null)
                return topics.AsQueryable().Where(c => c.IsFeatured == filter.IsFeatured && c.Category == filter.Category);
            if (filter.IsFeatured != null)
                return topics.AsQueryable().Where(c => c.IsFeatured == filter.IsFeatured);
            if (filter.Category != null)
                return topics.AsQueryable().Where(c => c.Category == filter.Category);

            return topics;
        }

        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task<IEnumerable<Topic>> GetTopics(int courseId)
    {
        return await dataContext.Set<Course>().Include(c => c.Topics).Where(e => e.Id == courseId).SelectMany(c => c.Topics).ToListAsync();
    }


    public async Task<IEnumerable<Lesson>> GetBuiltinLessons(int courseId)
    {
        return await dataContext.Set<Course>().Include(c => c.Lessons).Where(e => e.Id == courseId).SelectMany(c => c.Lessons).Where(l => l.IsCustom == false).ToListAsync();
    }

    public async Task<IEnumerable<Topic>> GetDefaultTopics(int courseId)
    {
        var course = await GetWithTopics(courseId);
        if (course != null)
        {
            return course.Topics.AsQueryable().Where(t => t.IsDefault);
        }

        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task<IEnumerable<User>> GetUsersWithTopics(int courseId)
    {
        return await dataContext.Set<Course>().Where(e => e.Id == courseId).Include(c => c.Users).ThenInclude(u => u.Topics).SelectMany(c => c.Users).ToListAsync();
    }

    public async Task<IEnumerable<User>> GetUsers(int courseId)
    {
        return await dataContext.Set<Course>().Where(e => e.Id == courseId).Include(c => c.Users).SelectMany(c => c.Users).ToListAsync();
    }

    public async Task<int> GetActiveLessonId(int courseId)
    {
        var userId = _roleGuard.user.Id;
        var userCourse = await GetUserCourse(courseId);

        var lessons = await dataContext.Set<Lesson>().Where(l => !l.IsCustom && l.CourseId == courseId).OrderBy(l => l.OrderOnMap).ToListAsync();
        var startPosition = -1;
        if (userCourse.SelectedLesson != null)
        {
            startPosition = lessons.Select((value, idx) => new { Value = value, Index = idx })
          .FirstOrDefault(l => l.Value.Id == userCourse.SelectedLessonId)?.Index ?? -1;
        }
        lessons = lessons.Skip(startPosition).ToList();

        if (!_roleGuard.roles.Contains("PREMIUM_USER"))
        {
            lessons = lessons.Where(l => l.Level < Entities.Enums.LessonLevel.C1).ToList();
        }



        var visibleUnlearnedLessons = await dataContext.Set<UserLesson>().Where(ul => ul.UserId == userId && ul.IsVisible && !ul.IsLearned).Select(ul => ul.Lesson).Where(l => !l.IsCustom && l.CourseId == courseId).ToListAsync();
        var availableLessons = lessons.Intersect(visibleUnlearnedLessons).ToList();
        availableLessons = availableLessons.OrderBy(l => l.OrderOnMap).ToList();


        var currentLesson = availableLessons.FirstOrDefault();
        if (currentLesson != null)
        {
            return currentLesson.Id;
        }

        else throw new MyBadException("No visible lesson on the study map was found.");

    }

    public async Task<UserCourse> GetUserCourse(int courseId)
    {
        var userId = _roleGuard.user.Id;
        var userCourse = await dataContext.Set<UserCourse>().Include(uc => uc.SelectedLesson).FirstOrDefaultAsync(e => e.CourseId == courseId && e.UserId == userId);
        if (userCourse != null)
        {
            return userCourse;

        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task SelectCourse(int courseId)
    {
        var course = await GetById(courseId);
        if (course != null)
        {
            var userId = _roleGuard.user.Id;
            var user = await dataContext.Set<User>().Include(u => u.SelectedCourse).FirstOrDefaultAsync(u => u.Id == userId);
            user.SelectedCourse = course;
        }
        else throw new InvalidIDException("Course does not exist.");
    }

    public async Task InitLessonsInCourse(int courseId)
    {
        var lessons = await dataContext.Set<Lesson>().Where(l => l.CourseId == courseId).ToListAsync();
        var userId = _roleGuard.user.Id;
        
        foreach (var lesson in lessons)
        {
            var userLesson = await dataContext.Set<UserLesson>().FirstOrDefaultAsync(ul => ul.LessonId == lesson.Id && ul.UserId == userId);
            if (userLesson == null)
            {
                dataContext.Set<UserLesson>().Add(new UserLesson 
                { 
                    LessonId = lesson.Id, 
                    UserId = userId, 
                    IsVisible = !lesson.IsCustom, // Built-in lessons are visible by default
                    IsLearned = false,
                    ItemsDone = 0
                });
            }
        }
    }

    public async Task InitLessonItemsInCourse(int courseId)
    {
        var lessonItems = await dataContext.Set<LessonItem>()
            .Where(li => li.Lessons.Any(l => l.CourseId == courseId))
            .ToListAsync();
        var userId = _roleGuard.user.Id;
        
        foreach (var item in lessonItems)
        {
            var userLessonItem = await dataContext.Set<UserLessonItem>().FirstOrDefaultAsync(uli => uli.LessonItemId == item.Id && uli.UserId == userId);
            if (userLessonItem == null)
            {
                dataContext.Set<UserLessonItem>().Add(new UserLessonItem 
                { 
                    LessonItemId = item.Id, 
                    UserId = userId,
                    ItemState = Entities.Enums.LessonItemState.New,
                    Easiness = 2.5,
                    Interval = 0,
                    Repetitions = 0,
                    IsFavorite = false
                });
            }
        }
    }

    public async Task InitTopicsInCourse(int courseId)
    {
        var topics = await dataContext.Set<Topic>().Where(t => t.CourseId == courseId).ToListAsync();
        var userId = _roleGuard.user.Id;
        
        foreach (var topic in topics)
        {
            var userTopic = await dataContext.Set<UserTopic>().FirstOrDefaultAsync(ut => ut.TopicId == topic.Id && ut.UserId == userId);
            if (userTopic == null)
            {
                dataContext.Set<UserTopic>().Add(new UserTopic 
                { 
                    TopicId = topic.Id, 
                    UserId = userId,
                    IsEnabled = topic.IsDefault,
                    LessonsActive = 0
                });
            }
        }
    }

    public async Task RemoveUser(int courseId)
    {
        var course = await GetWithUsers(courseId);
        if (course != null)
        {
            course.Users.Remove(_roleGuard.user);
            
            // Remove user's data for this course
            var userId = _roleGuard.user.Id;
            var userLessons = dataContext.Set<UserLesson>()
                .Where(ul => ul.UserId == userId && ul.Lesson.CourseId == courseId);
            dataContext.Set<UserLesson>().RemoveRange(userLessons);
            
            var userTopics = dataContext.Set<UserTopic>()
                .Where(ut => ut.UserId == userId && ut.Topic.CourseId == courseId);
            dataContext.Set<UserTopic>().RemoveRange(userTopics);
            
            var userLessonItems = dataContext.Set<UserLessonItem>()
                .Where(uli => uli.UserId == userId && uli.LessonItem.Lessons.Any(l => l.CourseId == courseId));
            dataContext.Set<UserLessonItem>().RemoveRange(userLessonItems);
        }
        else throw new InvalidIDException("Course does not exist.");
    }
}
