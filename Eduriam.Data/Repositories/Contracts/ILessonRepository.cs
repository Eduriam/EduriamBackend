using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILessonRepository : IRepositoryBase<Lesson>
{
    Task<IEnumerable<Lesson>> GetLessonsFromCourseAsync(int courseId, LessonFilter filter);
    Task<IEnumerable<Lesson>> GetBuiltInLessonsFromCourseOrderedAsync(int courseId, StudyMapFilter filter);
    Task AddFeedbackAsync(int lessonId, LessonFeedback feedback);
    Task<LessonFeedback?> GetFeedbackAsync(int lessonId);
    Task<Lesson> GetForUserAsync(int lessonId);
    Task<IEnumerable<User>> GetUsersAsync(int lessonId);
    Task<UserLesson> GetUserLessonAsync(int lessonId);
    Task<Lesson> GetWithItemsAsync(int lessonId);
}