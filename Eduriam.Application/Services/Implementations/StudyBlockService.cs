using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Extensions;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class StudyBlockService(AppDbContext dbContext) : IStudyBlockService
{
    public async Task<int> CreateStudyBlockAsync(StudyBlockCreateModel model)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == model.AtomId)
            ?? throw new NotFoundException("Atom does not exist.");

        var studyBlock = new StudyBlock
        {
            Type = model.Type!.Value,
            Mode = model.Mode!.Value,
            Order = model.Order,
            Content = model.Content,
            AtomId = atom.Id
        };

        dbContext.StudyBlocks.Add(studyBlock);
        await dbContext.SaveChangesAsync();

        return studyBlock.Id;
    }

    public Task<PagedResult<StudyBlockModel>> GetStudyBlocksAsync(StudyBlockFilter filter)
    {
        var query = dbContext.StudyBlocks.AsQueryable();

        if (filter.AtomId.HasValue)
        {
            query = query.Where(sb => sb.AtomId == filter.AtomId.Value);
        }

        return query
            .Select(sb => new StudyBlockModel
            {
                Id = sb.Id,
                Type = sb.Type,
                Mode = sb.Mode,
                Order = sb.Order,
                Content = sb.Content,
                AtomId = sb.AtomId
            })
            .ToPagedResultAsync(filter);
    }

    public async Task<StudyBlockModel?> GetStudyBlockByIdAsync(int studyBlockId)
    {
        return await dbContext.StudyBlocks
            .Select(sb => new StudyBlockModel
            {
                Id = sb.Id,
                Type = sb.Type,
                Mode = sb.Mode,
                Order = sb.Order,
                Content = sb.Content,
                AtomId = sb.AtomId
            })
            .FirstOrDefaultAsync(sb => sb.Id == studyBlockId);
    }

    public async Task UpdateStudyBlockAsync(int studyBlockId, StudyBlockUpdateModel model)
    {
        var studyBlock = await dbContext.StudyBlocks.FirstOrDefaultAsync(sb => sb.Id == studyBlockId)
            ?? throw new NotFoundException("Study block does not exist.");

        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == model.AtomId)
            ?? throw new NotFoundException("Atom does not exist.");

        studyBlock.Type = model.Type!.Value;
        studyBlock.Mode = model.Mode!.Value;
        studyBlock.Order = model.Order;
        studyBlock.Content = model.Content;
        studyBlock.AtomId = atom.Id;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteStudyBlockAsync(int studyBlockId)
    {
        var studyBlock = await dbContext.StudyBlocks.FirstOrDefaultAsync(sb => sb.Id == studyBlockId);

        if (studyBlock is null)
        {
            return;
        }

        dbContext.StudyBlocks.Remove(studyBlock);
        await dbContext.SaveChangesAsync();
    }
}
