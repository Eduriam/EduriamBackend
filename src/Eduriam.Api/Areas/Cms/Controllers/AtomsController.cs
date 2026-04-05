using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Services;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class AtomsController(IAtomService lessonItemService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<ActionResult<int>> CreateAtom([FromBody] AtomCreateModel model)
    {
        var atomId = await lessonItemService.CreateAtomAsync(model);
        return CreatedSingleAtAction(nameof(GetAtomById), new { atomId }, atomId);
    }

    [HttpGet("{atomId:int}")]
    public async Task<ActionResult<AtomModel>> GetAtomById(int atomId)
    {
        var atom = await lessonItemService.GetAtomByIdAsync(atomId);
        if (atom is null)
            return NotFound();

        return Single(atom);
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<AtomModel>>> GetAtoms([FromQuery] AtomFilter filter)
        => Collection(await lessonItemService.GetAtomsAsync(filter));

    [HttpPut("{atomId:int}")]
    public async Task<IActionResult> UpdateAtom(int atomId, [FromBody] AtomUpdateModel model)
    {
        await lessonItemService.UpdateAtomAsync(atomId, model);
        return NoContent();
    }

    [HttpDelete("{atomId:int}")]
    public async Task<IActionResult> DeleteAtom(int atomId)
    {
        await lessonItemService.DeleteAtomAsync(atomId);
        return NoContent();
    }
}
