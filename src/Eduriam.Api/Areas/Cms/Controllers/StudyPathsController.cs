using Eduriam.Application.Models.StudyPaths;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class StudyPathsController(IStudyPathService studyPathService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateStudyPath([FromBody] StudyPathCreateModel model)
    {
        var id = await studyPathService.CreateStudyPathAsync(model);
        return CreatedSingleAtAction(nameof(GetStudyPathById), new { studyPathId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetStudyPaths([FromQuery] PaginationFilter filter)
    {
        var result = await studyPathService.GetStudyPathsAsync(filter);
        return Collection(result);
    }

    [HttpGet("{studyPathId:int}")]
    public async Task<IActionResult> GetStudyPathById(int studyPathId)
    {
        return Single(await studyPathService.GetStudyPathByIdAsync(studyPathId));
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
