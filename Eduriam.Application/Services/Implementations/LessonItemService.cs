using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class LessonItemService(AppDbContext dbContext) : ILessonItemService
{
    public async Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == lessonItemId)
            ?? throw new NotFoundException("Atom does not exist.");

        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new NotFoundException("Lesson does not exist.");

        var lessonAtom = new LessonAtom
        {
            AtomId = atom.Id,
            LessonId = lesson.Id,
            Order = itemModel.OrderInLesson
        };

        dbContext.LessonAtoms.Add(lessonAtom);
        await dbContext.SaveChangesAsync();
    }

    public async Task<Atom?> GetAtomByIdAsync(int atomId)
    {
        return await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId);
    }

    public async Task UpdateAtomAsync(int atomId, Atom updateModel)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId)
            ?? throw new NotFoundException("Atom does not exist.");

        atom.ObjectiveName = updateModel.ObjectiveName;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAtomAsync(int atomId)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId);

        if (atom is null)
        {
            return;
        }

        dbContext.Atoms.Remove(atom);
        await dbContext.SaveChangesAsync();
    }
}
