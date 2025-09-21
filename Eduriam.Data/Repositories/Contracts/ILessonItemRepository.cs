using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILessonItemRepository : IRepositoryBase<LessonItem>
{
    void AddWord(Word word);
    void AddItem(LessonItem item);
    Task<IEnumerable<LessonItem>> GetNewInLessonOrdered(int lessonId);
    Task<IEnumerable<LessonItem>> GetOverdueToReviewInCourseOrdered(int courseId);
    Task<IEnumerable<LessonItem>> GetToReviewInLessonOrdered(int lessonId);
    Task<Word?> GetWordById(int wordId);
    Task<Word?> GetWordWithExamples(int wordId);
    Task<UserLessonItem> GetUserLessonItem(int itemId);
    Task RemoveExercise(int lessonItemId, Exercise exercise);
    Task AddToUser(int lessonItemId, User user);
    Task<IEnumerable<UserLesson>> GetUserLessons(int lessonItemId);
    Task<IEnumerable<Word>> GetVocabularyInCourse(int courseId, VocabularyFilter filter);
    Task<bool> WordInCourse(int wordId, int courseId);
    Task<bool> IsFavorite(int lessonItemId);
}