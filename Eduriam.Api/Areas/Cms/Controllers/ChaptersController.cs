using Eduriam.Application.Models.Chapters;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class ChaptersController(IChapterService chapterService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult> CreateChapter(CreateChapterModel model)
    {
        var id = await chapterService.CreateChapterAsync(model);
        return CreatedAtAction(nameof(GetChapter), new { chapterId = id }, new { id });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Chapter>>> GetChapters([FromQuery] int courseId)
    {
        return Ok(await chapterService.GetChaptersInCourseAsync(courseId));
    }

    [HttpGet("{chapterId}")]
    public async Task<ActionResult<Chapter>> GetChapter(int chapterId)
    {
        return Ok(await chapterService.GetChapterByIdAsync(chapterId));
    }

    [HttpPut("{chapterId}")]
    public async Task<ActionResult> UpdateChapter(int chapterId, UpdateChapterModel model)
    {
        await chapterService.UpdateChapterAsync(chapterId, model);
        return NoContent();
    }

    [HttpDelete("{chapterId}")]
    public async Task<ActionResult> DeleteChapter(int chapterId)
    {
        await chapterService.DeleteChapterAsync(chapterId);
        return NoContent();
    }
}
