using Eduriam.Api.Areas.Cms.Models;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Application.Services;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Areas.Cms.Controllers;

public class AtomsController(ILessonItemService lessonItemService) : BaseCmsApiController
{
    [HttpPut("{atomId}/lessons/{lessonId}")]
    public async Task<ActionResult> AddAtomToLesson(int lessonId, int atomId, [FromBody] AddAtomToLessonModel model)
    {
        var itemModel = new AddItemModel
        {
            OrderInLesson = model.OrderInLesson
        };
        await lessonItemService.AddLessonItemAsync(itemModel, lessonId, atomId);
        return NoContent();
    }

    [HttpGet("{atomId}")]
    public async Task<ActionResult<Atom>> GetAtom(int atomId)
    {
        return Ok(await lessonItemService.GetAtomByIdAsync(atomId));
    }

    [HttpPut("{atomId}")]
    public async Task<ActionResult> UpdateAtom(int atomId, UpdateAtomModel model)
    {
        var atom = new Atom
        {
            ObjectiveName = model.ObjectiveName
        };
        await lessonItemService.UpdateAtomAsync(atomId, atom);
        return NoContent();
    }

    [HttpDelete("{atomId}")]
    public async Task<ActionResult> DeleteAtom(int atomId)
    {
        await lessonItemService.DeleteAtomAsync(atomId);
        return NoContent();
    }
}
