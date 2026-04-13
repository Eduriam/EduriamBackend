using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Microsoft.EntityFrameworkCore;
using Eduriam.Application.Models.Atoms;
using Eduriam.Data.Results;
using Eduriam.Data.Extensions;
using Eduriam.Application.Mappers;

namespace Eduriam.Application.Services.Implementations;

public class AtomsService(AppDbContext dbContext, AtomMapper atomMapper) : IAtomService
{
    public async Task<AtomModel?> GetAtomByIdAsync(int atomId)
    {
        var entity = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId);
        return entity is not null
            ? atomMapper.ToAtomModel(entity)
            : null;
    }

    public async Task UpdateAtomAsync(int atomId, AtomUpdateModel model)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId)
            ?? throw new NotFoundException(ErrorCodes.Atoms.AtomNotFound);

        atom.ObjectiveName = model.ObjectiveName;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAtomAsync(int atomId)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId);

        if (atom is null)
        {
            return;
        }

        if (await dbContext.LessonAtoms.AnyAsync(la => la.AtomId == atomId)
            || await dbContext.Exercises.AnyAsync(e => e.AtomId == atomId)
            || await dbContext.UserAtomProgress.AnyAsync(uap => uap.AtomId == atomId)
            || await dbContext.StudyBlocks.AnyAsync(sb => sb.AtomId == atomId))
        {
            throw new HandledException(ErrorCodes.Courses.AtomDeleteHasDependencies);
        }

        dbContext.Atoms.Remove(atom);
        await dbContext.SaveChangesAsync();
    }

    public async Task<int> CreateAtomAsync(AtomCreateModel model)
    {
        var atom = new Atom
        {
            ObjectiveName = model.ObjectiveName
        };
        dbContext.Atoms.Add(atom);
        await dbContext.SaveChangesAsync();
        return atom.Id;
    }

    public Task<PagedResult<AtomModel>> GetAtomsAsync(AtomFilter filter)
    {
        var query = dbContext.Atoms.AsQueryable();

        if (filter.LessonId.HasValue)
        {
            query = query.Where(a => a.LessonAtoms.Any(la => la.LessonId == filter.LessonId.Value));
        }

        return atomMapper.ToAtomModelQueryable(query)
        .ToPagedResultAsync(filter);
    }
}
