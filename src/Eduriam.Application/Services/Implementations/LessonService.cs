using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Eduriam.Application.Models.Atoms;
using Eduriam.Data.Results;
using Eduriam.Data.Extensions;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Services.Implementations;

public class LessonService(
    AppDbContext dbContext,
    ICurrentUserContext userContext,
    LessonMapper lessonMapper) : ILessonService
{
    public async Task<int> CreateLessonAsync(LessonCreateModel model)
    {
        var section = await dbContext.Sections.FirstOrDefaultAsync(s => s.Id == model.SectionId)
            ?? throw new NotFoundException(ErrorCodes.Courses.SectionNotFound);

        var lesson = new Lesson
        {
            Name = model.Name,
            Description = model.Description,
            ThumbnailUrl = model.ThumbnailUrl,
            Order = model.Order ?? 0,
            SectionId = section.Id
        };
        dbContext.Lessons.Add(lesson);
        await dbContext.SaveChangesAsync();

        return lesson.Id;
    }

    public async Task<PagedResult<LessonModel>> GetLessonsAsync(LessonFilter filter)
    {
        var query = dbContext.Lessons.AsQueryable();

        if (filter.SectionId.HasValue)
        {
            query = query.Where(l => l.SectionId == filter.SectionId.Value);
        }

        return await lessonMapper.ToLessonModelQueryable(query)
            .ToPagedResultAsync(filter);
    }

    public async Task<GetLessonModel> GetLessonAsync(int lessonId)
    {
        var lesson = await dbContext.Lessons
            .Include(l => l.Section)
            .ThenInclude(s => s.Chapter)
            .FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new NotFoundException(ErrorCodes.Courses.LessonNotFound);

        var courseId = lesson.Section.Chapter.CourseId;

        var pathIdsForCourse = dbContext.StudyPathProducts
            .AsNoTracking()
            .Where(spc => spc.ProductId == courseId)
            .Select(spc => spc.ParentProductId);

        var isEnrolled = await dbContext.UserProducts
            .AsNoTracking()
            .AnyAsync(up => up.UserId == userContext.UserId && (
                (up.Product.Type == ProductType.Course && up.ProductId == courseId)
                || (up.Product.Type == ProductType.StudyPath && pathIdsForCourse.Contains(up.ProductId))));

        if (!isEnrolled)
            throw new HandledException(ErrorCodes.Courses.CourseNotRegisteredForUser);

        return lessonMapper.ToGetLessonModel(lesson);
    }

    public async Task<LessonModel?> GetLessonByIdAsync(int lessonId)
    {
        return await lessonMapper.ToLessonModelQueryable(dbContext.Lessons)
            .FirstOrDefaultAsync(l => l.Id == lessonId);
    }

    public async Task UpdateLessonAsync(int lessonId, LessonUpdateModel model)
    {
        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new NotFoundException(ErrorCodes.Courses.LessonNotFound);

        lesson.Name = model.Name;
        lesson.Description = model.Description;
        lesson.ThumbnailUrl = model.ThumbnailUrl;
        lesson.Order = model.Order ?? lesson.Order;

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteLessonAsync(int lessonId)
    {
        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId);

        if (lesson is null)
        {
            return;
        }

        if (await dbContext.LessonAtoms.AnyAsync(la => la.LessonId == lessonId)
            || await dbContext.UserLessons.AnyAsync(ul => ul.LessonId == lessonId))
        {
            throw new HandledException(ErrorCodes.Courses.LessonDeleteHasDependencies);
        }

        dbContext.Lessons.Remove(lesson);
        await dbContext.SaveChangesAsync();
    }

    public async Task AddAtomAsync(AtomAddToLessonModel model, int lessonId, int atomId)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId)
            ?? throw new NotFoundException(ErrorCodes.Atoms.AtomNotFound);

        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new NotFoundException(ErrorCodes.Courses.LessonNotFound);

        var lessonAtom = new LessonAtom
        {
            AtomId = atom.Id,
            LessonId = lesson.Id,
            Order = model.OrderInLesson
        };

        dbContext.LessonAtoms.Add(lessonAtom);
        await dbContext.SaveChangesAsync();
    }
}
