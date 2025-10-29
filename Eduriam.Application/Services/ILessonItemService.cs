using Eduriam.Application.Models.LessonItems;

namespace Eduriam.Application.Services;

public interface ILessonItemService
{
    Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId);
}