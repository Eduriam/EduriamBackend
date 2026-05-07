using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Microsoft.EntityFrameworkCore;
using Eduriam.Data.Results;
using Eduriam.Data.Extensions;

namespace Eduriam.Application.Services.Implementations;

using Eduriam.Application.Mappers;

public class ChapterService(AppDbContext dbContext, ChapterMapper chapterMapper) : IChapterService
{
    public async Task<int> CreateChapterAsync(ChapterCreateModel model)
    {
        var course = await dbContext.Products.FirstOrDefaultAsync(c => c.Id == model.CourseId && c.Type == ProductType.Course)
            ?? throw new NotFoundException(ErrorCodes.Courses.CourseNotFound);

        var chapter = new Chapter
        {
            Name = model.Name,
            Order = model.Order!.Value,
            CourseId = course.Id,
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

        return await chapterMapper.ToChapterModelQueryable(query)
            .ToPagedResultAsync(filter);
    }

    public async Task<ChapterModel?> GetChapterByIdAsync(int chapterId)
    {
        return await chapterMapper.ToChapterModelQueryable(dbContext.Chapters)
            .FirstOrDefaultAsync(ch => ch.Id == chapterId);
    }

    public async Task UpdateChapterAsync(int chapterId, ChapterUpdateModel model)
    {
        var chapter = await dbContext.Chapters.FirstOrDefaultAsync(ch => ch.Id == chapterId)
            ?? throw new NotFoundException(ErrorCodes.Courses.ChapterNotFound);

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
            throw new HandledException(ErrorCodes.Courses.ChapterDeleteHasDependencies);
        }

        dbContext.Chapters.Remove(chapter);
        await dbContext.SaveChangesAsync();
    }
}
