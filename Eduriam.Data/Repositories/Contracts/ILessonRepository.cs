using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILessonRepository : IRepositoryBase<Lesson>
{
    Task<bool> AddLessonItemAsync(int lessonId, LessonItem item);
    Task AddLessonItemWithOrderAsync(int lessonId, LessonItem item, int? orderInLesson);
    Task AddTopicAsync(int lessonId, Topic topic);
    Task RemoveTopicAsync(int lessonId, Topic topic);
    Task<IEnumerable<Lesson>> GetLessonsFromCourseAsync(int courseId, LessonFilter filter);
    Task<IEnumerable<Lesson>> GetBuiltInLessonsFromCourseOrderedAsync(int courseId, StudyMapFilter filter);
    Task<bool> IsFavoriteAsync(int lessonId);
    Task<IEnumerable<UserTopic>> GetUserTopicsAsync(int lessonId);
    Task<bool> EnableOwnAsync(int lessonId);
    Task<bool> EnableLessonAsync(int userId, int lessonId);
    Task<bool> DisableOwnAsync(int lessonId);
    Task AddFeedbackAsync(int lessonId, LessonFeedback feedback);
    Task SetFavoriteAsync(int lessonId, bool favorite);
    Task DeleteCustomAsync(int lessonId);
    Task<bool> IsVisibleAsync(int userId, int lessonId);
    Task<bool> IsVisibleToSelfAsync(int lessonId);
    Task<LessonFeedback?> GetFeedbackAsync(int lessonId);
    Task<Lesson> GetForUserAsync(int lessonId);
    Task AddToSelfAsync(int lessonId);
    Task AddToUserAsync(int lessonId, User user);
    Task<bool> UserHasAccessAsync(int lessonId);
    Task<IEnumerable<User>> GetUsersAsync(int lessonId);
    Task<UserLesson> GetUserLessonAsync(int lessonId);
    Task<Lesson> GetWithItemsAsync(int lessonId);
    Task<bool> RemoveWordAsync(int lessonId, Word item);
    Task<Lesson?> GetFirstInCourseByLevelAsync(int courseId, LessonLevel level);
}