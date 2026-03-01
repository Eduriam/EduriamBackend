using Eduriam.Application.Models.Sections;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class SectionsController(ISectionService sectionService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateSection(CreateSectionModel model)
    {
        var id = await sectionService.CreateSectionAsync(model);
        return CreatedAtAction(nameof(GetSection), new { sectionId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetSections([FromQuery] int chapterId)
    {
        return Ok(await sectionService.GetSectionsInChapterAsync(chapterId));
    }

    [HttpGet("{sectionId}")]
    public async Task<IActionResult> GetSection(int sectionId)
    {
        return Ok(await sectionService.GetSectionByIdAsync(sectionId));
    }

    [HttpPut("{sectionId}")]
    public async Task<IActionResult> UpdateSection(int sectionId, UpdateSectionModel model)
    {
        await sectionService.UpdateSectionAsync(sectionId, model);
        return NoContent();
    }

    [HttpDelete("{sectionId}")]
    public async Task<IActionResult> DeleteSection(int sectionId)
    {
        await sectionService.DeleteSectionAsync(sectionId);
        return NoContent();
    }
}
