using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Data;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public partial class CourseCatalogService(
    AppDbContext dbContext,
    ICourseProgressComputation courseProgressComputation,
    ICurrentUserContext currentUserContext) : ICourseCatalogService
{
    private sealed record CatalogSortRow(CourseCatalogItemKind Kind, int Id, string Name);

    public async Task<PagedResult<CourseCatalogItemModelBase>> GetCatalogAsync(PaginationFilter filter)
    {
        var courseRows = await dbContext.Courses
            .AsNoTracking()
            .Select(c => new CatalogSortRow(CourseCatalogItemKind.Course, c.Id, c.Name))
            .ToListAsync();

        var pathRows = await dbContext.StudyPaths
            .AsNoTracking()
            .Select(p => new CatalogSortRow(CourseCatalogItemKind.LearningPath, p.Id, p.Name))
            .ToListAsync();

        var merged = MergeAndSortCatalogRows(courseRows, pathRows);
        var totalItems = merged.Count;
        var skip = (filter.Page - 1) * filter.PageSize;
        var pageRows = merged.Skip(skip).Take(filter.PageSize).ToList();

        var courseIdsOnPage = pageRows.Where(r => r.Kind == CourseCatalogItemKind.Course).Select(r => r.Id).ToList();
        var pathIdsOnPage = pageRows.Where(r => r.Kind == CourseCatalogItemKind.LearningPath).Select(r => r.Id).ToList();

        var courseModels = await BuildCourseModelsAsync(courseIdsOnPage);
        var pathModels = await BuildLearningPathModelsAsync(pathIdsOnPage);

        var items = new List<CourseCatalogItemModelBase>(pageRows.Count);
        foreach (var row in pageRows)
        {
            items.Add(row.Kind == CourseCatalogItemKind.Course
                ? courseModels[row.Id]
                : pathModels[row.Id]);
        }

        return new PagedResult<CourseCatalogItemModelBase>(items, totalItems, filter.Page, filter.PageSize);
    }

    public async Task<CourseCatalogItemModelBase> GetByIdAsync(int id, CourseCatalogItemKind kind)
    {
        if (kind == CourseCatalogItemKind.Course)
        {
            var map = await BuildCourseModelsAsync([id]);
            return map.TryGetValue(id, out var model)
                ? model
                : throw new NotFoundException(ErrorCodes.CourseNotFound);
        }

        var pathMap = await BuildLearningPathModelsAsync([id]);
        return pathMap.TryGetValue(id, out var pathModel)
            ? pathModel
            : throw new NotFoundException(ErrorCodes.StudyPathNotFound);
    }

    private static List<CatalogSortRow> MergeAndSortCatalogRows(IReadOnlyList<CatalogSortRow> courseRows,
        IReadOnlyList<CatalogSortRow> pathRows) =>
            courseRows
                .Concat(pathRows)
                .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(r => r.Kind)
                .ThenBy(r => r.Id)
                .ToList();
}
