namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductLearningPathModel : ProductModelBase
{
    public IReadOnlyList<ProductMemberSummaryModel> MemberProducts { get; set; } = [];
}
