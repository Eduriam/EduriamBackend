using Eduriam.Data.Constants;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;


public class CourseRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : RepositoryBase<Course>(dataContext), ICourseRepository
{
    private async Task<Course?> GetWithUsersAsync(int courseId)
        => await _dbContext.Set<Course>()
            .FirstOrDefaultAsync(e => e.Id == courseId);

    public async Task<IEnumerable<Course>> FindByFilterAsync(CourseFilter filter)
    {
        return await GetAllAsync();
    }

    public async Task<Course> AddUserAsync(int courseId)
    {
        var course = await GetWithUsersAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");
        
        return course;
    }

    public async Task<bool> IsEnrolledAsync(int courseId)
    {
        var course = await GetWithUsersAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");

        return course.UserCourses.Any(x => x.UserId == roleGuard.User.Id);
    }

    public async Task<int> GetActiveLessonIdAsync(int courseId)
    {
        var userId = roleGuard.User.Id;
        var userCourse = await GetUserCourseAsync(courseId);

        var lessons = await _dbContext.Set<Lesson>()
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

        var visibleUnlearnedLessons = await _dbContext.Set<UserLesson>()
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

    public async Task<UserCourse> GetUserCourseAsync(int courseId)
    {
        var userCourse = await _dbContext.Set<UserCourse>().Include(uc => uc.SelectedLesson)
            .FirstOrDefaultAsync(e => e.CourseId == courseId && e.UserId == roleGuard.User.Id)
                ?? throw new InvalidIdException("Course does not exist.");

        return userCourse;
    }

    public async Task SelectCourseAsync(int courseId)
    {
        var course = await GetByIdAsync(courseId) ?? throw new InvalidIdException("Course does not exist.");
        
        var user = await _dbContext.Set<User>().Include(u => u.SelectedCourse)
            .FirstAsync(u => u.Id == roleGuard.User.Id);

        user.SelectedCourse = course;
    }

    public async Task InitLessonsInCourseAsync(int courseId)
    {
        var lessons = await _dbContext.Set<Lesson>()
            .Where(l => l.CourseId == courseId)
            .ToListAsync();
        var userId = roleGuard.User.Id;
        
        foreach (var lesson in lessons)
        {
            var userLesson = await _dbContext.Set<UserLesson>()
                .FirstOrDefaultAsync(ul => ul.LessonId == lesson.Id && ul.UserId == userId);
            if (userLesson is null)
            {
                _dbContext.Set<UserLesson>().Add(new UserLesson 
                { 
                    LessonId = lesson.Id, 
                    UserId = userId,
                    IsCompleted = false,
                });
            }
        }
    }

    public async Task InitLessonItemsInCourseAsync(int courseId)
    {
        var lessonItemIds = await _dbContext.Set<Atom>()
            .Select(li => li.Id)
            .ToListAsync();
        var userId = roleGuard.User.Id;

        foreach (var itemId in lessonItemIds)
        {
            var userLessonItem = await _dbContext.Set<UserAtomProgress>()
                .FirstOrDefaultAsync(uli => uli.AtomId == itemId && uli.UserId == userId);
            if (userLessonItem == null)
            {
                _dbContext.Set<UserAtomProgress>().Add(new UserAtomProgress
                {
                    AtomId = itemId,
                    UserId = userId,
                    ItemState = LessonItemState.New,
                    Easiness = 2.5,
                    Interval = 0,
                    Repetitions = 0
                });
            }
        }
    }
}
