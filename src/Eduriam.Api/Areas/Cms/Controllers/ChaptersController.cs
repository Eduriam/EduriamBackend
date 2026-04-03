using Eduriam.Application.Models.Chapters;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class ChaptersController(IChapterService chapterService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateChapter([FromBody] ChapterCreateModel model)
    {
        var id = await chapterService.CreateChapterAsync(model);
        return CreatedSingleAtAction(nameof(GetChapterById), new { chapterId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetChapters([FromQuery] ChapterFilter filter)
    {
        return Collection(await chapterService.GetChaptersAsync(filter));
    }

    [HttpGet("{chapterId:int}")]
    public async Task<IActionResult> GetChapterById(int chapterId)
    {
        return Single(await chapterService.GetChapterByIdAsync(chapterId));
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
