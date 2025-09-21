using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILessonRepository : IRepositoryBase<Lesson>
{
    Task<bool> AddLessonItem(int lessonId, LessonItem item);
    Task AddLessonItemWithOrder(int lessonId, LessonItem item, double? orderInLesson);
    void AddAuthor(Lesson lesson);
    Task AddTopic(int lessonId, Topic topic);
    Task RemoveTopic(int lessonId, Topic topic);
    Task<IEnumerable<Lesson>> GetLessonsFromCourse(int courseId, LessonFilter filter);
    Task<IEnumerable<Lesson>> GetBuiltInLessonsFromCourseOrdered(int courseId, StudyMapFilter filter);
    public bool IsFavorite(int id);
    public Task<IEnumerable<UserTopic>> GetUserTopics(int lessonId);
    Task<bool> EnableOwn(int lessonId);
    Task<bool> EnableLesson(int userId, int lessonId);
    Task<bool> DisableOwn(int lessonId);
    Task AddFeedback(int lessonId, LessonFeedback feedback);
    Task SetFavorite(int lessonId, bool favorite);
    Task DeleteCustom(int lessonId);
    bool IsVisible(int userId, int lessonId);
    bool IsVisibleToSelf(int lessonId);
    Task<LessonFeedback?> GetFeedback(int lessonId);
    Task<Lesson> GetForUser(int lessonId);
    Task AddToSelf(int lessonId);
    Task AddToUser(int lessonId, User user);
    Task<bool> UserHasAccess(int lessonId);
    Task<IEnumerable<User>> GetUsers(int lessonId);
    Task<UserLesson> GetUserLesson(int lessonId);
    Task<Lesson> GetWithItems(int lessonId);
    Task<bool> RemoveWord(int lessonId, Word item);
    Task<Lesson?> GetFirstInCourseByLevel(int courseId, LessonLevel level);
}