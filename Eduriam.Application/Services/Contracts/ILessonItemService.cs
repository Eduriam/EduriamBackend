using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonItemService
{
    Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId);
    CreateItemRespModel CreateLessonItem(CreateItemModel createItemModel);
    CreateWordRespModel CreateWord(CreateWordModel createWordModel);
    Task<IEnumerable<GetWordBriefModel>> GetVocabularyInCourseAsync(int courseId, VocabularyFilter filter);
    Task AddWordToCustomAsync(int courseId, int lessonId, int wordId);
    Task RemoveWordFromCustomAsync(int courseId, int lessonId, int wordId);
    Task<GetWordModel> GetWordDetailsAsync(int courseId, int wordId);
    Task ModifyWordStatusAsync(int courseId, int wordId, LessonItemStatusModel lessonItemStatusModel);
}