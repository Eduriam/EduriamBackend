using Eduriam.Application.Models.Chapters;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class ChapterService(AppDbContext dbContext) : IChapterService
{
    public async Task<int> CreateChapterAsync(CreateChapterModel model)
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

    public async Task<IEnumerable<Chapter>> GetChaptersInCourseAsync(int courseId)
    {
        if(!await dbContext.Courses.AnyAsync(c => c.Id == courseId))
            throw new NotFoundException("Course does not exist.");

        return await dbContext.Chapters
            .Where(ch => ch.CourseId == courseId)
            .OrderBy(ch => ch.Order)
            .ToListAsync();
    }

    public async Task<Chapter?> GetChapterByIdAsync(int chapterId)
    {
        return await dbContext.Chapters.FirstOrDefaultAsync(ch => ch.Id == chapterId);
    }

    public async Task UpdateChapterAsync(int chapterId, UpdateChapterModel model)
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

        dbContext.Chapters.Remove(chapter);
        await dbContext.SaveChangesAsync();
    }
}
