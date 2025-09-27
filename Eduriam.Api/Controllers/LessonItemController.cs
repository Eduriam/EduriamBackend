using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Constants;
using Eduriam.Data.Filters;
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
        await lessonItemService.AddLessonItem(itemModel, lessonId, lessonItemId);
        return NoContent();
    }

    [HttpPost("vocabulary"), Authorize(Roles = RoleNames.Admin)]
    public ActionResult<CreateWordRespModel> CreateWord(CreateWordModel createWordModel)
    {
        return Ok(lessonItemService.CreateWord(createWordModel));
    }

    [HttpGet("vocabulary/courses/{courseId}"), Authorize]
    public async Task<ActionResult<IEnumerable<GetWordBriefModel>>> GetVocabularyInCourse(int courseId, [FromQuery] VocabularyFilter filter)
    {
        return Ok(await lessonItemService.GetVocabularyInCourse(courseId, filter));
    }

    [HttpGet("vocabulary/{wordId}/courses/{courseId}"), Authorize]
    public async Task<ActionResult<GetWordModel>> GetWordDetails(int courseId, int wordId)
    {
        return Ok(await lessonItemService.GetWordDetails(courseId, wordId));
    }

    [HttpPatch("vocabulary/{wordId}/courses/{courseId}/status"), Authorize]
    public async Task<ActionResult<GetWordModel>> ModifyWordStatus(int courseId, int wordId, LessonItemStatusModel lessonItemStatusModel)
    {
        await lessonItemService.ModifyWordStatus(courseId, wordId, lessonItemStatusModel);
        return Ok(await lessonItemService.GetWordDetails(courseId, wordId));
    }

    [HttpPut("{lessonItemId}/courses/{courseId}/lessons/{lessonId}"), Authorize]
    public async Task<ActionResult> AddWordToCustom(int courseId, int lessonId, int lessonItemId)
    {
        await lessonItemService.AddWordToCustom(courseId, lessonId, lessonItemId);
        return NoContent();
    }

    [HttpDelete("{lessonItemId}/courses/{courseId}/lessons/{lessonId}"), Authorize]
    public async Task<ActionResult> RemoveWordFromCustom(int courseId, int lessonId, int lessonItemId)
    {
        await lessonItemService.RemoveWordFromCustom(courseId, lessonId, lessonItemId);
        return NoContent();
    }
}
