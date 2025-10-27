using Eduriam.Application.Models.LessonItems;

namespace Eduriam.Application.Services.Contracts;

public interface ILessonItemService
{
    Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId);
    CreateItemRespModel CreateLessonItem(CreateItemModel createItemModel);
}