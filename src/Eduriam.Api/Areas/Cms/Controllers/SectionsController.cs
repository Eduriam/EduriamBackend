using Eduriam.Application.Models.Sections;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class SectionsController(ISectionService sectionService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateSection(SectionCreateModel model)
    {
        var id = await sectionService.CreateSectionAsync(model);
        return CreatedSingleAtAction(nameof(GetSectionById), new { sectionId = id }, new { id });
    }

    [HttpGet]
    public async Task<IActionResult> GetSections([FromQuery] SectionFilter filter)
    {
        return Ok(await sectionService.GetSectionsAsync(filter));
    }

    [HttpGet("{sectionId:int}")]
    public async Task<IActionResult> GetSectionById(int sectionId)
    {
        return Ok(await sectionService.GetSectionByIdAsync(sectionId));
    }

    [HttpPut("{sectionId:int}")]
    public async Task<IActionResult> UpdateSection(int sectionId, SectionUpdateModel model)
    {
        await sectionService.UpdateSectionAsync(sectionId, model);
        return NoContent();
    }

    [HttpDelete("{sectionId:int}")]
    public async Task<IActionResult> DeleteSection(int sectionId)
    {
        await sectionService.DeleteSectionAsync(sectionId);
        return NoContent();
    }
}
