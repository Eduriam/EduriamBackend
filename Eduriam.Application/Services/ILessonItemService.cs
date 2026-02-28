using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface ILessonItemService
{
    Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId);
    Task<Atom?> GetAtomByIdAsync(int atomId);
    Task UpdateAtomAsync(int atomId, Atom updateModel);
    Task DeleteAtomAsync(int atomId);
}
