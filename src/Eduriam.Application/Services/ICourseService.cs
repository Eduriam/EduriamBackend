using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface ICourseService
{
    Task<int> CreateCourseAsync(CourseCreateModel model);
    Task<PagedResult<ProductBaseModel>> GetProductsAsync(PaginationFilter filter);
    Task<PagedResult<ProductBaseModel>> GetRecommendedProductsAsync(PaginationFilter filter);
    Task<Product?> GetCourseByIdAsync(int courseId);
    Task<CourseChapterModel> GetCourseChapterAsync(int courseId, int chapterId);
    Task UpdateCourseAsync(int courseId, CourseUpdateModel model);
    Task DeleteCourseAsync(int courseId);
}
