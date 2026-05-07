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

        var path = new Product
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

        for (var i = 0; i < model.CourseIds.Count; i++)
        {
            path.PathItems.Add(new StudyPathProduct
            {
                ProductId = model.CourseIds[i],
                Order = i
            });
        }

        dbContext.Products.Add(path);
        await dbContext.SaveChangesAsync();
        return path.Id;
    }

    public async Task<PagedResult<StudyPathListItemModel>> GetStudyPathsAsync(PaginationFilter filter)
    {
        var query = dbContext.Products
            .Where(p => p.Type == ProductType.StudyPath)
            .OrderBy(p => p.Id)
            .Select(p => new StudyPathListItemModel
            {
                Id = p.Id,
                Name = p.Name,
                CourseCount = p.PathItems.Count,
                Category = p.Category,
                LogoId = p.LogoId,
                ShortDescription = p.ShortDescription,
                Premium = p.Premium,
            });

        return await query.ToPagedResultAsync(filter);
    }

    public async Task<StudyPathDetailModel?> GetStudyPathByIdAsync(int studyPathId)
    {
        var path = await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Type == ProductType.StudyPath)
            .Include(p => p.PathItems)
            .ThenInclude(spc => spc.MemberProduct)
            .FirstOrDefaultAsync(p => p.Id == studyPathId);

        if (path is null)
        {
            return null;
        }

        var courses = path.PathItems
            .OrderBy(spc => spc.Order)
            .Select(spc => new StudyPathProductItemModel
            {
                Id = spc.MemberProduct.Id,
                Name = spc.MemberProduct.Name,
                ThumbnailUrl = spc.MemberProduct.ThumbnailUrl,
            })
            .ToList();

        return new StudyPathDetailModel
        {
            Id = path.Id,
            Name = path.Name,
            Description = path.Description,
            ThumbnailUrl = path.ThumbnailUrl,
            Category = path.Category,
            LogoId = path.LogoId,
            ShortDescription = path.ShortDescription,
            Premium = path.Premium,
            Courses = courses,
        };
    }

    public async Task UpdateStudyPathAsync(int studyPathId, StudyPathUpdateModel model)
    {
        var path = await dbContext.Products
            .Where(p => p.Type == ProductType.StudyPath)
            .Include(p => p.PathItems)
            .FirstOrDefaultAsync(p => p.Id == studyPathId)
            ?? throw new NotFoundException(ErrorCodes.Courses.StudyPathNotFound);

        await EnsureAllCoursesExistAsync(model.CourseIds);

        path.Type = ProductType.StudyPath;
        path.Name = model.Name;
        path.Description = model.Description;
        path.ThumbnailUrl = model.ThumbnailUrl;
        path.Category = model.Category;
        path.LogoId = model.LogoId;
        path.ShortDescription = model.ShortDescription;
        path.Premium = model.Premium;

        path.PathItems.Clear();
        for (var i = 0; i < model.CourseIds.Count; i++)
        {
            path.PathItems.Add(new StudyPathProduct
            {
                ProductId = model.CourseIds[i],
                Order = i
            });
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteStudyPathAsync(int studyPathId)
    {
        var path = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == studyPathId && p.Type == ProductType.StudyPath);
        if (path is null)
        {
            return;
        }

        dbContext.Products.Remove(path);
        await dbContext.SaveChangesAsync();
    }

    private async Task EnsureAllCoursesExistAsync(IReadOnlyList<int> courseIds)
    {
        if (courseIds.Count == 0)
        {
            return;
        }

        var existingCount = await dbContext.Products.CountAsync(p => courseIds.Contains(p.Id) && p.Type == ProductType.Course);
        if (existingCount != courseIds.Count)
        {
            throw new HandledException(ErrorCodes.Common.ValidationFailed);
        }
    }
}
