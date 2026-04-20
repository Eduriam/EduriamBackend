using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class CourseMapper
{
    [MapProperty(nameof(Product.Id), nameof(ProductCourseModel.Id))]
    [MapProperty(nameof(Product.Name), nameof(ProductCourseModel.Name))]
    [MapProperty(nameof(Product.ThumbnailUrl), nameof(ProductCourseModel.ThumbnailUrl), Use = nameof(NormalizeThumbnailUrl))]
    [MapProperty(nameof(Product.Category), nameof(ProductCourseModel.Category))]
    [MapProperty(nameof(Product.LogoId), nameof(ProductCourseModel.LogoId))]
    [MapProperty(nameof(Product.ShortDescription), nameof(ProductCourseModel.ShortDescription))]
    [MapProperty(nameof(Product.Premium), nameof(ProductCourseModel.Premium))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.UserProgress))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.Enrolled))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.UserCertificate))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.StudyMode))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.Prerequisites))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.UpcomingLessonId))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.Chapters))]
    public partial ProductCourseModel ToProductModel(Product course);
    public partial IEnumerable<ProductCourseModel> ToProductModels(IEnumerable<Product> courses);
    private static string NormalizeThumbnailUrl(string? url) => url ?? string.Empty;
}
