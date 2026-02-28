using Eduriam.Application.Models.Sections;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class SectionService(AppDbContext dbContext) : ISectionService
{
    public async Task<int> CreateSectionAsync(CreateSectionModel model)
    {
        var chapter = await dbContext.Chapters.FirstOrDefaultAsync(ch => ch.Id == model.ChapterId)
            ?? throw new InvalidIdException("Chapter does not exist.");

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

    public async Task<IEnumerable<Section>> GetSectionsInChapterAsync(int chapterId)
    {
        if (await dbContext.Chapters.AnyAsync(ch => ch.Id == chapterId))
        {
            throw new InvalidIdException("Chapter does not exist.");
        }

        return await dbContext.Sections
            .Where(s => s.ChapterId == chapterId)
            .OrderBy(s => s.Order)
            .ToListAsync();
    }

    public async Task<Section?> GetSectionByIdAsync(int sectionId)
    {
        return await dbContext.Sections.FirstOrDefaultAsync(s => s.Id == sectionId);
    }

    public async Task UpdateSectionAsync(int sectionId, UpdateSectionModel model)
    {
        var section = await dbContext.Sections.FirstOrDefaultAsync(s => s.Id == sectionId)
            ?? throw new InvalidIdException("Section does not exist.");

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

        dbContext.Sections.Remove(section);
        await dbContext.SaveChangesAsync();
    }
}
