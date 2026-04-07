using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Data;
using Eduriam.Data.Enums;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public partial class ProductService(AppDbContext dbContext, ICourseProgressComputation courseProgressComputation,
    ICurrentUserContext currentUserContext) : IProductService
{
    private sealed record CatalogSortRow(CourseCatalogProductKind Kind, int Id, string Name);

    public async Task<PagedResult<CourseCatalogProductModelBase>> GetCatalogAsync(PaginationFilter filter)
    {
        var baseQuery = dbContext.Products
            .AsNoTracking()
            .Select(p => new CatalogSortRow(
                p.Type == ProductType.Course ? CourseCatalogProductKind.Course : CourseCatalogProductKind.LearningPath,
                p.Id,
                p.Name));

        var totalItems = await baseQuery.CountAsync();
        var skip = (filter.Page - 1) * filter.PageSize;

        var pageRows = await baseQuery
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Kind)
            .ThenBy(r => r.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        var courseStudyProductIds = pageRows.Where(r => r.Kind == CourseCatalogProductKind.Course).Select(r => r.Id).ToList();
        var pathStudyProductIds = pageRows.Where(r => r.Kind == CourseCatalogProductKind.LearningPath).Select(r => r.Id).ToList();

        var courseModels = await BuildCourseModelsByProductIdsAsync(courseStudyProductIds);
        var pathModels = await BuildLearningPathModelsByProductIdsAsync(pathStudyProductIds);

        var items = new List<CourseCatalogProductModelBase>(pageRows.Count);
        foreach (var row in pageRows)
        {
            items.Add(row.Kind == CourseCatalogProductKind.Course
                ? courseModels[row.Id]
                : pathModels[row.Id]);
        }

        return new PagedResult<CourseCatalogProductModelBase>(items, totalItems, filter.Page, filter.PageSize);
    }

    public async Task<CourseCatalogProductModelBase> GetByIdAsync(int productId)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product is null)
            throw new NotFoundException(ErrorCodes.ProductNotFound);

        return product.Type == ProductType.Course
            ? (await BuildCourseModelsByProductIdsAsync([productId]))[productId]
            : (await BuildLearningPathModelsByProductIdsAsync([productId]))[productId];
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
