namespace Eduriam.Application.Models.Courses.Catalog;

public class CourseCatalogLearningPathModel : CourseCatalogProductModelBase
{
    public IReadOnlyList<LearningPathCourseSummaryModel> Courses { get; set; } = [];
}
