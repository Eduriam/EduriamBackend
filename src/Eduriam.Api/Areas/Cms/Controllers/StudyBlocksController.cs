using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Base;
using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Application.Services;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class StudyBlocksController(IStudyBlockService studyBlockService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult<CreatedEntityIdModel>> CreateStudyBlock([FromBody] StudyBlockCreateModel model)
    {
        var id = await studyBlockService.CreateStudyBlockAsync(model);
        return CreatedSingleAtAction(nameof(GetStudyBlockById), new { studyBlockId = id }, new CreatedEntityIdModel(id));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<StudyBlockModel>>> GetStudyBlocks([FromQuery] StudyBlockFilter filter)
        => Collection(await studyBlockService.GetStudyBlocksAsync(filter));

    [HttpGet("{studyBlockId:int}")]
    public async Task<ActionResult<StudyBlockModel>> GetStudyBlockById(int studyBlockId)
    {
        var block = await studyBlockService.GetStudyBlockByIdAsync(studyBlockId);
        if (block is null)
            return NotFound();

        return Single(block);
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
