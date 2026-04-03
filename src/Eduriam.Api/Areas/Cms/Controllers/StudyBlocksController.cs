using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class StudyBlocksController(IStudyBlockService studyBlockService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateStudyBlock([FromBody] StudyBlockCreateModel model)
    {
        var id = await studyBlockService.CreateStudyBlockAsync(model);
        return CreatedSingleAtAction(nameof(GetStudyBlockById), new { studyBlockId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetStudyBlocks([FromQuery] StudyBlockFilter filter)
    {
        return Collection(await studyBlockService.GetStudyBlocksAsync(filter));
    }

    [HttpGet("{studyBlockId:int}")]
    public async Task<IActionResult> GetStudyBlockById(int studyBlockId)
    {
        return Single(await studyBlockService.GetStudyBlockByIdAsync(studyBlockId));
    }

    [HttpPut("{studyBlockId:int}")]
    public async Task<IActionResult> UpdateStudyBlock(int studyBlockId, [FromBody] StudyBlockUpdateModel model)
    {
        await studyBlockService.UpdateStudyBlockAsync(studyBlockId, model);
        return NoContent();
    }

    [HttpDelete("{studyBlockId:int}")]
    public async Task<IActionResult> DeleteStudyBlock(int studyBlockId)
    {
        await studyBlockService.DeleteStudyBlockAsync(studyBlockId);
        return NoContent();
    }
}
