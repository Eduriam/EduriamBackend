using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class AtomsController(IAtomService lessonItemService) : BaseCmsApiController
{
    [HttpPost]
    public async Task<IActionResult> CreateAtom([FromBody] AtomCreateModel model)
    {
        var atomId = await lessonItemService.CreateAtomAsync(model);
        return CreatedSingleAtAction(nameof(GetAtomById), new { id = atomId }, atomId);
    }

    [HttpGet("{atomId:int}")]
    public async Task<IActionResult> GetAtomById(int atomId)
    {
        return Single(await lessonItemService.GetAtomByIdAsync(atomId));
    }

    [HttpGet]
    public async Task<IActionResult> GetAtoms([FromQuery] AtomFilter filter)
    {
        return Collection(await lessonItemService.GetAtomsAsync(filter));
    }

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
