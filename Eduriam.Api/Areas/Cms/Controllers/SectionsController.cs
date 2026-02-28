using Eduriam.Application.Models.Sections;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class SectionsController(ISectionService sectionService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult> CreateSection(CreateSectionModel model)
    {
        var id = await sectionService.CreateSectionAsync(model);
        return CreatedAtAction(nameof(GetSection), new { sectionId = id }, new { id });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Section>>> GetSections([FromQuery] int chapterId)
    {
        return Ok(await sectionService.GetSectionsInChapterAsync(chapterId));
    }

    [HttpGet("{sectionId}")]
    public async Task<ActionResult<Section>> GetSection(int sectionId)
    {
        return Ok(await sectionService.GetSectionByIdAsync(sectionId));
    }

    [HttpPut("{sectionId}")]
    public async Task<ActionResult> UpdateSection(int sectionId, UpdateSectionModel model)
    {
        await sectionService.UpdateSectionAsync(sectionId, model);
        return NoContent();
    }

    [HttpDelete("{sectionId}")]
    public async Task<ActionResult> DeleteSection(int sectionId)
    {
        await sectionService.DeleteSectionAsync(sectionId);
        return NoContent();
    }
}
