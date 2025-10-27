using AutoMapper;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;

namespace Eduriam.Application.Services;

public class LessonItemService(ILessonItemRepository lessonItemRepository, ILessonRepository lessonRepository, AppDbContenxt dbContext,
    IMapper mapper) : ILessonItemService
{

    public CreateItemRespModel CreateLessonItem(CreateItemModel createItemModel)
    {
        var item = mapper.Map<LessonItem>(createItemModel);
        lessonItemRepository.AddItem(item);
        dbContext.SaveChanges();
        return mapper.Map<CreateItemRespModel>(item);
    }

    public async Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId)
    {
        var lesson = await lessonRepository.GetByIdAsync(lessonId) 
            ?? throw new InvalidIdException("Lesson does not exist.");

        var item = await lessonItemRepository.GetByIdAsync(lessonItemId) 
            ?? throw new InvalidIdException("Lesson item does not exist.");

        if (item.Type != lesson.Type)
            throw new LessonTypeMismatchException();

        await lessonRepository.AddLessonItemWithOrderAsync(lesson.Id, item, itemModel.OrderInLesson);

        var users = await lessonRepository.GetUsersAsync(lessonId);
        foreach (var user in users)
        {
            await lessonItemRepository.AddToUserAsync(lessonItemId, user);
        }

        await dbContext.SaveChangesAsync();
    }
}
