using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class CourseMapper
{
    [MapProperty(nameof(Product.Id), nameof(ProductModel.Id))]
    [MapProperty(nameof(Product.Name), nameof(ProductModel.Name))]
    [MapProperty(nameof(Product.ThumbnailUrl), nameof(ProductModel.ThumbnailUrl), Use = nameof(NormalizeThumbnailUrl))]
    [MapProperty(nameof(Product.Category), nameof(ProductModel.Category))]
    [MapProperty(nameof(Product.LogoId), nameof(ProductModel.LogoId))]
    [MapProperty(nameof(Product.ShortDescription), nameof(ProductModel.ShortDescription))]
    [MapProperty(nameof(Product.Premium), nameof(ProductModel.Premium))]
    [MapperIgnoreTarget(nameof(ProductModel.IsEnrolled))]
    [MapperIgnoreTarget(nameof(ProductModel.Prerequisites))]
    public partial ProductModel ToProductModel(Product course);
    public partial IEnumerable<ProductModel> ToProductModels(IEnumerable<Product> courses);
    private static string NormalizeThumbnailUrl(string? url) => url ?? string.Empty;
}
