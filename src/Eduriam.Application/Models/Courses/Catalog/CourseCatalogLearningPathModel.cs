namespace Eduriam.Application.Models.Courses.Catalog;

public class CourseCatalogLearningPathModel : CourseCatalogItemModelBase
{
    public IReadOnlyList<LearningPathCourseSummaryModel> Courses { get; set; } = [];
}
