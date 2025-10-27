using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILessonItemRepository : IRepositoryBase<LessonItem>
{
    void AddItem(LessonItem item);
    Task<IEnumerable<LessonItem>> GetNewInLessonOrderedAsync(int lessonId);
    Task<IEnumerable<LessonItem>> GetOverdueToReviewInCourseOrderedAsync(int courseId);
    Task<IEnumerable<LessonItem>> GetToReviewInLessonOrderedAsync(int lessonId);
    Task<UserLessonItem> GetUserLessonItemAsync(int itemId);
    Task RemoveExerciseAsync(int lessonItemId, Exercise exercise);
    Task AddToUserAsync(int lessonItemId, User user);
    Task<IEnumerable<UserLesson>> GetUserLessonsAsync(int lessonItemId);
}