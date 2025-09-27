using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Relations;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILessonItemRepository : IRepositoryBase<LessonItem>
{
    void AddWord(Word word);
    void AddItem(LessonItem item);
    Task<IEnumerable<LessonItem>> GetNewInLessonOrderedAsync(int lessonId);
    Task<IEnumerable<LessonItem>> GetOverdueToReviewInCourseOrderedAsync(int courseId);
    Task<IEnumerable<LessonItem>> GetToReviewInLessonOrderedAsync(int lessonId);
    Task<Word?> GetWordByIdAsync(int wordId);
    Task<Word?> GetWordWithExamplesAsync(int wordId);
    Task<UserLessonItem> GetUserLessonItemAsync(int itemId);
    Task RemoveExerciseAsync(int lessonItemId, Exercise exercise);
    Task AddToUserAsync(int lessonItemId, User user);
    Task<IEnumerable<UserLesson>> GetUserLessonsAsync(int lessonItemId);
    Task<IEnumerable<Word>> GetVocabularyInCourseAsync(int courseId, VocabularyFilter filter);
    Task<bool> WordInCourseAsync(int wordId, int courseId);
    Task<bool> IsFavoriteAsync(int lessonItemId);
}