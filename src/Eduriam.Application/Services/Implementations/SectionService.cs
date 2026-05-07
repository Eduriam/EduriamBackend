using Eduriam.Application.Models.Sections;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Microsoft.EntityFrameworkCore;
using Eduriam.Data.Results;
using Eduriam.Data.Extensions;
using Eduriam.Application.Mappers;

namespace Eduriam.Application.Services.Implementations;

public class SectionService(AppDbContext dbContext, SectionMapper sectionMapper) : ISectionService
{
    public async Task<int> CreateSectionAsync(SectionCreateModel model)
    {
        var chapter = await dbContext.Chapters.FirstOrDefaultAsync(ch => ch.Id == model.ChapterId)
            ?? throw new NotFoundException(ErrorCodes.Courses.ChapterNotFound);

        var section = new Section
        {
            Name = model.Name,
            Order = model.Order!.Value,
            ChapterId = chapter.Id
        };
        dbContext.Sections.Add(section);
        await dbContext.SaveChangesAsync();

        return section.Id;
    }

    public async Task<PagedResult<SectionModel>> GetSectionsAsync(SectionFilter filter)
    {
        var query = dbContext.Sections.AsQueryable();

        if (filter.ChapterId.HasValue)
        {
            query = query.Where(s => s.ChapterId == filter.ChapterId.Value);
        }

        return await sectionMapper.ToSectionModelQueryable(query)
            .ToPagedResultAsync(filter);
    }

    public async Task<SectionModel?> GetSectionByIdAsync(int sectionId)
    {
        return await sectionMapper.ToSectionModelQueryable(dbContext.Sections)
            .FirstOrDefaultAsync(s => s.Id == sectionId);
    }

    public async Task UpdateSectionAsync(int sectionId, SectionUpdateModel model)
    {
        var section = await dbContext.Sections.FirstOrDefaultAsync(s => s.Id == sectionId)
            ?? throw new NotFoundException(ErrorCodes.Courses.SectionNotFound);

        section.Name = model.Name;
        section.Order = model.Order!.Value;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteSectionAsync(int sectionId)
    {
        var section = await dbContext.Sections.FirstOrDefaultAsync(s => s.Id == sectionId);

        if (section is null)
        {
            return;
        }

        if (await dbContext.Lessons.AnyAsync(l => l.SectionId == sectionId))
        {
            throw new HandledException(ErrorCodes.Courses.SectionDeleteHasDependencies);
        }

        dbContext.Sections.Remove(section);
        await dbContext.SaveChangesAsync();
    }
}
