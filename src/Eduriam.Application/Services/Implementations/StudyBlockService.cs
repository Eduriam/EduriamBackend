using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Extensions;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;
using Eduriam.Application.Mappers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;

namespace Eduriam.Application.Services.Implementations;

public class StudyBlockService(AppDbContext dbContext, StudyMapper studyMapper) : IStudyBlockService
{
    public async Task<int> CreateStudyBlockAsync(StudyBlockCreateModel model)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == model.AtomId)
            ?? throw new NotFoundException(ErrorCodes.Atoms.AtomNotFound);

        var studyBlock = new StudyBlock
        {
            Type = model.Type!.Value,
            Mode = model.Mode!.Value,
            Order = model.Order,
            Content = ParseContent(model.Content),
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

        return studyMapper.ToStudyBlockModelQueryable(query)
            .ToPagedResultAsync(filter);
    }

    public async Task<StudyBlockModel?> GetStudyBlockByIdAsync(int studyBlockId)
    {
        return await studyMapper.ToStudyBlockModelQueryable(dbContext.StudyBlocks)
            .FirstOrDefaultAsync(sb => sb.Id == studyBlockId);
    }

    public async Task UpdateStudyBlockAsync(int studyBlockId, StudyBlockUpdateModel model)
    {
        var studyBlock = await dbContext.StudyBlocks.FirstOrDefaultAsync(sb => sb.Id == studyBlockId)
            ?? throw new NotFoundException(ErrorCodes.StudySessions.StudyBlockNotFound);

        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == model.AtomId)
            ?? throw new NotFoundException(ErrorCodes.Atoms.AtomNotFound);

        studyBlock.Type = model.Type!.Value;
        studyBlock.Mode = model.Mode!.Value;
        studyBlock.Order = model.Order;
        studyBlock.Content = ParseContent(model.Content);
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

    private static JsonDocument ParseContent(JToken content)
        => JsonDocument.Parse(content.ToString(Formatting.None));
}
