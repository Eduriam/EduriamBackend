using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Base;
using Eduriam.Application.Models.StudyPaths;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class StudyPathsController(IStudyPathService studyPathService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult<CreatedEntityIdModel>> CreateStudyPath([FromBody] StudyPathCreateModel model)
    {
        var id = await studyPathService.CreateStudyPathAsync(model);
        return CreatedSingleAtAction(nameof(GetStudyPathById), new { studyPathId = id }, new CreatedEntityIdModel(id));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<StudyPathListItemModel>>> GetStudyPaths([FromQuery] PaginationFilter filter)
    {
        var result = await studyPathService.GetStudyPathsAsync(filter);
        return Collection(result);
    }

    [HttpGet("{studyPathId:int}")]
    public async Task<ActionResult<StudyPathDetailModel>> GetStudyPathById(int studyPathId)
    {
        var path = await studyPathService.GetStudyPathByIdAsync(studyPathId);
        if (path is null)
            return NotFound();

        return Single(path);
    }

    [HttpPut("{studyPathId:int}")]
    public async Task<IActionResult> UpdateStudyPath(int studyPathId, [FromBody] StudyPathUpdateModel model)
    {
        await studyPathService.UpdateStudyPathAsync(studyPathId, model);
        return NoContent();
    }

    [HttpDelete("{studyPathId:int}")]
    public async Task<IActionResult> DeleteStudyPath(int studyPathId)
    {
        await studyPathService.DeleteStudyPathAsync(studyPathId);
        return NoContent();
    }
}
