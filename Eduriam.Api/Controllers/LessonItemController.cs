using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[ApiController]
public class LessonItemController : ControllerBase
{
    private readonly ILessonItemService _lessonItemService;

    public LessonItemController(ILessonItemService lessonItemService)
    {
        _lessonItemService = lessonItemService;
    }

    [HttpPost, Authorize(Roles = "ADMIN")]
    [Route("lesson-items")]
    public ActionResult<CreateItemRespModel> CreateLessonItem(CreateItemModel createItemModel)
    {
        return Ok(_lessonItemService.CreateLessonItem(createItemModel));
    }

    [HttpPut, Authorize(Roles = "ADMIN")]
    [Route("lessons/{lessonId}/lesson-items/{lessonItemId}")]
    public async Task<ActionResult> AddLessonItem(AddItemModel itemModel, long lessonId, long lessonItemId)
    {
        await _lessonItemService.AddLessonItem(itemModel, lessonId, lessonItemId);
        return NoContent();
    }

    [HttpPost, Authorize(Roles = "ADMIN")]
    [Route("lesson-items/vocabulary")]
    public ActionResult<CreateWordRespModel> CreateWord(CreateWordModel createWordModel)
    {
        return Ok(_lessonItemService.CreateWord(createWordModel));
    }

    [HttpGet, Authorize]
    [Route("/user/courses/{courseId}/vocabulary")]
    public async Task<ActionResult<IEnumerable<GetWordBriefModel>>> GetVocabularyInCourse(long courseId, [FromQuery] VocabularyFilter filter)
    {
        return Ok(await _lessonItemService.GetVocabularyInCourse(courseId, filter));
    }

    [HttpGet, Authorize]
    [Route("/user/courses/{courseId}/vocabulary/{wordId}")]
    public async Task<ActionResult<GetWordModel>> GetWordDetails(long courseId, long wordId)
    {
        return Ok(await _lessonItemService.GetWordDetails(courseId, wordId));
    }

    [HttpPatch, Authorize]
    [Route("/user/courses/{courseId}/vocabulary/{wordId}")]
    public async Task<ActionResult<GetWordModel>> ModifyWordStatus(long courseId, long wordId, LessonItemStatusModel lessonItemStatusModel)
    {
        await _lessonItemService.ModifyWordStatus(courseId, wordId, lessonItemStatusModel);
        return Ok(await _lessonItemService.GetWordDetails(courseId, wordId));
    }

    [HttpPut, Authorize]
    [Route("user/courses/{courseId}/lessons/{lessonId}/lesson-items/{lessonItemId}")]
    public async Task<ActionResult> AddWordToCustom(long courseId, long lessonId, long lessonItemId)
    {
        await _lessonItemService.AddWordToCustom(courseId, lessonId, lessonItemId);
        return NoContent();
    }

    [HttpDelete, Authorize]
    [Route("user/courses/{courseId}/lessons/{lessonId}/lesson-items/{lessonItemId}")]
    public async Task<ActionResult> RemoveWordFromCustom(long courseId, long lessonId, long lessonItemId)
    {
        await _lessonItemService.RemoveWordFromCustom(courseId, lessonId, lessonItemId);
        return NoContent();
    }

}
