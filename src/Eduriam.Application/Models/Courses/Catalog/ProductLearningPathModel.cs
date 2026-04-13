namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductLearningPathModel : ProductlBaseModel
{
    public IReadOnlyList<ProductMemberSummaryModel> MemberProducts { get; set; } = [];
}
