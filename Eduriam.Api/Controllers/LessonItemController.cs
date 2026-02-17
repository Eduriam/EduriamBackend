using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Services;
using Eduriam.Data.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class LessonItemController(ILessonItemService lessonItemService) : BaseApiController
{
    [HttpPut("{lessonItemId}/lessons/{lessonId}"), Authorize(Roles = RoleNames.Admin)]
    public async Task<ActionResult> AddLessonItem(int lessonId, int lessonItemId, [FromBody] AddItemModel itemModel)
    {
        await lessonItemService.AddLessonItemAsync(itemModel, lessonId, lessonItemId);
        return NoContent();
    }
}
