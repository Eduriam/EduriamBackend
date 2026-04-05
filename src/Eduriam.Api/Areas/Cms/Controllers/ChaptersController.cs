using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Base;
using Eduriam.Application.Models.Chapters;
using Eduriam.Application.Services;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class ChaptersController(IChapterService chapterService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult<CreatedEntityIdModel>> CreateChapter([FromBody] ChapterCreateModel model)
    {
        var id = await chapterService.CreateChapterAsync(model);
        return CreatedSingleAtAction(nameof(GetChapterById), new { chapterId = id }, new CreatedEntityIdModel(id));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ChapterModel>>> GetChapters([FromQuery] ChapterFilter filter)
        => Collection(await chapterService.GetChaptersAsync(filter));

    [HttpGet("{chapterId:int}")]
    public async Task<ActionResult<ChapterModel>> GetChapterById(int chapterId)
    {
        var chapter = await chapterService.GetChapterByIdAsync(chapterId);
        if (chapter is null)
            return NotFound();

        return Single(chapter);
    }

    [HttpPut("{chapterId:int}")]
    public async Task<IActionResult> UpdateChapter(int chapterId, [FromBody] ChapterUpdateModel model)
    {
        await chapterService.UpdateChapterAsync(chapterId, model);
        return NoContent();
    }

    [HttpDelete("{chapterId:int}")]
    public async Task<IActionResult> DeleteChapter(int chapterId)
    {
        await chapterService.DeleteChapterAsync(chapterId);
        return NoContent();
    }
}
