using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class AtomsController(IAtomService lessonItemService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateAtom([FromBody] AtomCreateModel model)
    {
        var atomId = await lessonItemService.CreateAtomAsync(model);
        return Single(atomId);
    }

    [HttpGet("{atomId}")]
    public async Task<IActionResult> GetAtom(int atomId)
    {
        return Single(await lessonItemService.GetAtomByIdAsync(atomId));
    }

    [HttpGet]
    public async Task<IActionResult> GetAtoms([FromQuery] AtomFilter filter)
    {
        return Collection(await lessonItemService.GetAtomsAsync(filter));
    }

    [HttpPut("{atomId}")]
    public async Task<IActionResult> UpdateAtom(int atomId, [FromBody] AtomUpdateModel model)
    {
        var atom = new Atom
        {
            ObjectiveName = model.ObjectiveName
        };
        await lessonItemService.UpdateAtomAsync(atomId, atom);
        return NoContent();
    }

    [HttpDelete("{atomId}")]
    public async Task<IActionResult> DeleteAtom(int atomId)
    {
        await lessonItemService.DeleteAtomAsync(atomId);
        return NoContent();
    }
}
