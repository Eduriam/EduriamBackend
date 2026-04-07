namespace Eduriam.Application.Models.Courses.Catalog;

public class CourseCatalogLearningPathModel : ProductModelBase
{
    public IReadOnlyList<StudyPathCourseSummaryModel> Courses { get; set; } = [];
}
