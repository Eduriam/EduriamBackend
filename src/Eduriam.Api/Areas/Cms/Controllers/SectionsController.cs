using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Base;
using Eduriam.Application.Models.Sections;
using Eduriam.Application.Services;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class SectionsController(ISectionService sectionService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult<CreatedEntityIdModel>> CreateSection(SectionCreateModel model)
    {
        var id = await sectionService.CreateSectionAsync(model);
        return CreatedSingleAtAction(nameof(GetSectionById), new { sectionId = id }, new CreatedEntityIdModel(id));
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<SectionModel>>> GetSections([FromQuery] SectionFilter filter)
    {
        var result = await sectionService.GetSectionsAsync(filter);
        return Collection(result);
    }

    [HttpGet("{sectionId:int}")]
    public async Task<ActionResult<SectionModel>> GetSectionById(int sectionId)
    {
        var section = await sectionService.GetSectionByIdAsync(sectionId);
        if (section is null)
            return NotFound();

        return Single(section);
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
