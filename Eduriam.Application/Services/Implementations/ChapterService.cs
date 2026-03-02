using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Eduriam.Data.Results;
using Eduriam.Data.Extensions;

namespace Eduriam.Application.Services.Implementations;

public class ChapterService(AppDbContext dbContext) : IChapterService
{
    public async Task<int> CreateChapterAsync(ChapterCreateModel model)
    {
        var course = await dbContext.Courses.FirstOrDefaultAsync(c => c.Id == model.CourseId)
            ?? throw new NotFoundException("Course does not exist.");

        var chapter = new Chapter
        {
            Name = model.Name,
            Order = model.Order!.Value,
            Course = course
        };
        dbContext.Chapters.Add(chapter);
        await dbContext.SaveChangesAsync();

        return chapter.Id;
    }

    public async Task<PagedResult<ChapterModel>> GetChaptersAsync(ChapterFilter filter)
    {
        var query = dbContext.Chapters.AsQueryable();

        if (filter.CourseId.HasValue)
        {
            query = query.Where(ch => ch.CourseId == filter.CourseId.Value);
        }

        return await query
            .Select(x => new ChapterModel
            {
                Id = x.Id,
                Name = x.Name,
                CourseId = x.CourseId,
                Order = x.Order
            })
            .ToPagedResultAsync(filter);
    }

    public async Task<ChapterModel?> GetChapterByIdAsync(int chapterId)
    {
        return await dbContext.Chapters
            .Select(x => new ChapterModel
            {
                Id = x.Id,
                Name = x.Name,
                CourseId = x.CourseId,
                Order = x.Order
            })
            .FirstOrDefaultAsync(ch => ch.Id == chapterId);
    }

    public async Task UpdateChapterAsync(int chapterId, ChapterUpdateModel model)
    {
        var chapter = await dbContext.Chapters.FirstOrDefaultAsync(ch => ch.Id == chapterId)
            ?? throw new NotFoundException("Chapter does not exist.");

        chapter.Name = model.Name;
        chapter.Order = model.Order!.Value;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteChapterAsync(int chapterId)
    {
        var chapter = await dbContext.Chapters.FirstOrDefaultAsync(ch => ch.Id == chapterId);

        if (chapter is null)
        {
            return;
        }

        if (await dbContext.Sections.AnyAsync(s => s.ChapterId == chapterId))
        {
            throw new HandledException("Chapter cannot be deleted because dependent records exist.");
        }

        dbContext.Chapters.Remove(chapter);
        await dbContext.SaveChangesAsync();
    }
}
