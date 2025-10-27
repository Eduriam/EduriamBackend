using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class LessonItemController(ILessonItemService lessonItemService) : BaseApiController
{
    [HttpPost, Authorize(Roles = RoleNames.Admin)]
    public ActionResult<CreateItemRespModel> CreateLessonItem(CreateItemModel createItemModel)
    {
        return Ok(lessonItemService.CreateLessonItem(createItemModel));
    }

    [HttpPut("{lessonItemId}/lessons/{lessonId}"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> AddLessonItem(AddItemModel itemModel, int lessonId, int lessonItemId)
    {
        await lessonItemService.AddLessonItemAsync(itemModel, lessonId, lessonItemId);
        return NoContent();
    }
}
