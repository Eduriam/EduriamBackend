using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductLearningPathModel : ProductBaseModel
{
    public override ProductType Type => ProductType.StudyPath;
    public IReadOnlyList<ProductMemberSummaryModel> MemberProducts { get; set; } = [];
}
