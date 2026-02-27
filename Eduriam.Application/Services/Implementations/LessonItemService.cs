using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class LessonItemService(AppDbContext dbContext) : ILessonItemService
{
    public async Task AddLessonItemAsync(AddItemModel itemModel, int lessonId, int lessonItemId)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == lessonItemId)
            ?? throw new InvalidIdException("Atom does not exist.");

        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new InvalidIdException("Lesson does not exist.");

        var lessonAtom = new LessonAtoms
        {
            Atom = atom,
            Lesson = lesson,
            Order = itemModel.OrderInLesson
        };

        dbContext.LessonItemsLessons.Add(lessonAtom);
        await dbContext.SaveChangesAsync();
    }

    public async Task<Atom> GetAtomByIdAsync(int atomId)
    {
        return await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId)
            ?? throw new InvalidIdException("Atom does not exist.");
    }

    public async Task UpdateAtomAsync(int atomId, Atom updateModel)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId)
            ?? throw new InvalidIdException("Atom does not exist.");

        atom.ObjectiveName = updateModel.ObjectiveName;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAtomAsync(int atomId)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId)
            ?? throw new InvalidIdException("Atom does not exist.");

        dbContext.Atoms.Remove(atom);
        await dbContext.SaveChangesAsync();
    }
}
