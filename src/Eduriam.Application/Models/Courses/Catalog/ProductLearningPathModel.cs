namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductLearningPathModel : ProductBaseModel
{
    public IReadOnlyList<ProductMemberSummaryModel> MemberProducts { get; set; } = [];
}
