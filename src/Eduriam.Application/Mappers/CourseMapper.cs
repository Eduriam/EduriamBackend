using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class CourseMapper
{
    [MapProperty(nameof(Course.Product) + "." + nameof(Product.Id), nameof(GetCourseModel.Id))]
    [MapProperty(nameof(Course.Product) + "." + nameof(Product.Name), nameof(GetCourseModel.Name))]
    [MapProperty(nameof(Course.Product) + "." + nameof(Product.ThumbnailUrl), nameof(GetCourseModel.ThumbnailUrl), Use = nameof(NormalizeThumbnailUrl))]
    [MapProperty(nameof(Course.Product) + "." + nameof(Product.Category), nameof(GetCourseModel.Category))]
    [MapProperty(nameof(Course.Product) + "." + nameof(Product.LogoId), nameof(GetCourseModel.LogoId))]
    [MapProperty(nameof(Course.Product) + "." + nameof(Product.ShortDescription), nameof(GetCourseModel.ShortDescription))]
    [MapProperty(nameof(Course.Product) + "." + nameof(Product.Premium), nameof(GetCourseModel.Premium))]
    [MapperIgnoreTarget(nameof(GetCourseModel.IsEnrolled))]
    [MapperIgnoreTarget(nameof(GetCourseModel.Prerequisites))]
    public partial GetCourseModel ToGetCourseModel(Course course);
    public partial IEnumerable<GetCourseModel> ToGetCourseModels(IEnumerable<Course> courses);
    private static string NormalizeThumbnailUrl(string? url) => url ?? string.Empty;
}
