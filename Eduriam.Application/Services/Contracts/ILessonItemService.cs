using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonItemService
{
    Task AddLessonItem(AddItemModel itemModel, long lessonId, long lessonItemId);
    CreateItemRespModel CreateLessonItem(CreateItemModel createItemModel);
    CreateWordRespModel CreateWord(CreateWordModel createWordModel);
    Task<IEnumerable<GetWordBriefModel>> GetVocabularyInCourse(long courseId, VocabularyFilter filter);
    Task AddWordToCustom(long courseId, long lessonId, long wordId);
    Task RemoveWordFromCustom(long courseId, long lessonId, long wordId);
    Task<GetWordModel> GetWordDetails(long courseId, long wordId);
    Task ModifyWordStatus(long courseId, long wordId, LessonItemStatusModel lessonItemStatusModel);
}