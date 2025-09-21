using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonItemService
{
    Task AddLessonItem(AddItemModel itemModel, int lessonId, int lessonItemId);
    CreateItemRespModel CreateLessonItem(CreateItemModel createItemModel);
    CreateWordRespModel CreateWord(CreateWordModel createWordModel);
    Task<IEnumerable<GetWordBriefModel>> GetVocabularyInCourse(int courseId, VocabularyFilter filter);
    Task AddWordToCustom(int courseId, int lessonId, int wordId);
    Task RemoveWordFromCustom(int courseId, int lessonId, int wordId);
    Task<GetWordModel> GetWordDetails(int courseId, int wordId);
    Task ModifyWordStatus(int courseId, int wordId, LessonItemStatusModel lessonItemStatusModel);
}