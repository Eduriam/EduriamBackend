using AutoMapper;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;
using Eduriam.Application.Models.Atoms;
using Eduriam.Data.Results;
using Eduriam.Data.Extensions;

namespace Eduriam.Application.Services.Implementations;

public class LessonService(AppDbContext dbContext, ICurrentUserContext userContext, IMapper mapper) : ILessonService
{
    public async Task<int> CreateLessonAsync(LessonCreateModel model)
    {
        var section = await dbContext.Sections.FirstOrDefaultAsync(s => s.Id == model.SectionId)
            ?? throw new NotFoundException("Section does not exist.");

        var lesson = new Lesson
        {
            Name = model.Name,
            Description = model.Description,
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

        return await query.
            Select(x => new LessonModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Order = x.Order,
                SectionId = x.SectionId
            })
            .ToPagedResultAsync(filter);
    }

    public async Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId)
    {
        var isEnrolled = await dbContext.Courses
            .Where(c => c.Id == courseId)
            .SelectMany(c => c.UserCourses)
            .AnyAsync(uc => uc.UserId == userContext.UserId);

        if (!isEnrolled)
            throw new HandledException("There is no such course registered for this user.");

        var lesson = await dbContext.Lessons
            .FirstOrDefaultAsync(l => l.Id == lessonId)
                ?? throw new NotFoundException("Lesson does not exist.");

        if (lesson.Section.Chapter.CourseId != courseId)
            throw new HandledException("No such lesson in this course.");

        var lessonModel = mapper.Map<GetLessonModel>(lesson);

        return lessonModel;
    }

    public async Task<LessonModel?> GetLessonByIdAsync(int lessonId)
    {
        return await dbContext.Lessons
            .Select(x => new LessonModel
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Order = x.Order,
                SectionId = x.SectionId
            })
            .FirstOrDefaultAsync(l => l.Id == lessonId);
    }

    public async Task UpdateLessonAsync(int lessonId, LessonUpdateModel model)
    {
        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new NotFoundException("Lesson does not exist.");

        lesson.Name = model.Name;
        lesson.Description = model.Description;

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
            throw new HandledException("Lesson cannot be deleted because dependent records exist.");
        }

        dbContext.Lessons.Remove(lesson);
        await dbContext.SaveChangesAsync();
    }

    public async Task AddAtomAsync(AtomAddToLessonModel model, int lessonId, int atomId)
    {
        var atom = await dbContext.Atoms.FirstOrDefaultAsync(a => a.Id == atomId)
            ?? throw new NotFoundException("Atom does not exist.");

        var lesson = await dbContext.Lessons.FirstOrDefaultAsync(l => l.Id == lessonId)
            ?? throw new NotFoundException("Lesson does not exist.");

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
