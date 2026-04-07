using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.StudyPaths;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class StudyPathService(AppDbContext dbContext) : IStudyPathService
{
    public async Task<int> CreateStudyPathAsync(StudyPathCreateModel model)
    {
        await EnsureAllCoursesExistAsync(model.CourseIds);

        var product = new Product
        {
            Type = ProductType.StudyPath,
            Name = model.Name,
            Description = model.Description,
            ThumbnailUrl = model.ThumbnailUrl,
            Category = model.Category,
            LogoId = model.LogoId,
            ShortDescription = model.ShortDescription,
            Premium = model.Premium,
        };

        var path = new StudyPath
        {
            Product = product,
        };

        for (var i = 0; i < model.CourseIds.Count; i++)
        {
            path.StudyPathCourses.Add(new StudyPathCourse
            {
                CourseId = model.CourseIds[i],
                Order = i
            });
        }

        dbContext.StudyPaths.Add(path);
        await dbContext.SaveChangesAsync();
        return path.Id;
    }

    public async Task<PagedResult<StudyPathListItemModel>> GetStudyPathsAsync(PaginationFilter filter)
    {
        var query = dbContext.StudyPaths
            .OrderBy(p => p.Id)
            .Select(p => new StudyPathListItemModel
            {
                Id = p.Id,
                Name = p.Product!.Name,
                CourseCount = p.StudyPathCourses.Count,
                Category = p.Product!.Category,
                LogoId = p.Product!.LogoId,
                ShortDescription = p.Product!.ShortDescription,
                Premium = p.Product!.Premium,
            });

        return await query.ToPagedResultAsync(filter);
    }

    public async Task<StudyPathDetailModel?> GetStudyPathByIdAsync(int studyPathId)
    {
        var path = await dbContext.StudyPaths
            .AsNoTracking()
            .Include(p => p.Product)
            .Include(p => p.StudyPathCourses)
            .ThenInclude(spc => spc.Course)
            .ThenInclude(c => c.Product)
            .FirstOrDefaultAsync(p => p.Id == studyPathId);

        if (path is null)
        {
            return null;
        }

        var courses = path.StudyPathCourses
            .OrderBy(spc => spc.Order)
            .Select(spc => new StudyPathCourseItemModel
            {
                Id = spc.Course.Id,
                Name = spc.Course.Product!.Name,
                ThumbnailUrl = spc.Course.Product!.ThumbnailUrl,
            })
            .ToList();

        return new StudyPathDetailModel
        {
            Id = path.Id,
            Name = path.Product!.Name,
            Description = path.Product!.Description,
            ThumbnailUrl = path.Product!.ThumbnailUrl,
            Category = path.Product!.Category,
            LogoId = path.Product!.LogoId,
            ShortDescription = path.Product!.ShortDescription,
            Premium = path.Product!.Premium,
            Courses = courses,
        };
    }

    public async Task UpdateStudyPathAsync(int studyPathId, StudyPathUpdateModel model)
    {
        var path = await dbContext.StudyPaths
            .Include(p => p.StudyPathCourses)
            .Include(p => p.Product)
            .FirstOrDefaultAsync(p => p.Id == studyPathId)
            ?? throw new NotFoundException(ErrorCodes.StudyPathNotFound);

        await EnsureAllCoursesExistAsync(model.CourseIds);

        if (path.Product is null)
        {
            path.Product = new Product { Type = ProductType.StudyPath };
        }

        path.Product.Name = model.Name;
        path.Product.Description = model.Description;
        path.Product.ThumbnailUrl = model.ThumbnailUrl;
        path.Product.Category = model.Category;
        path.Product.LogoId = model.LogoId;
        path.Product.ShortDescription = model.ShortDescription;
        path.Product.Premium = model.Premium;

        path.StudyPathCourses.Clear();
        for (var i = 0; i < model.CourseIds.Count; i++)
        {
            path.StudyPathCourses.Add(new StudyPathCourse
            {
                CourseId = model.CourseIds[i],
                Order = i
            });
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteStudyPathAsync(int studyPathId)
    {
        var path = await dbContext.StudyPaths.FirstOrDefaultAsync(p => p.Id == studyPathId);
        if (path is null)
        {
            return;
        }

        dbContext.StudyPaths.Remove(path);
        await dbContext.SaveChangesAsync();
    }

    private async Task EnsureAllCoursesExistAsync(IReadOnlyList<int> courseIds)
    {
        if (courseIds.Count == 0)
        {
            return;
        }

        var existingCount = await dbContext.Courses.CountAsync(c => courseIds.Contains(c.Id));
        if (existingCount != courseIds.Count)
        {
            throw new HandledException(ErrorCodes.ValidationFailed);
        }
    }
}
