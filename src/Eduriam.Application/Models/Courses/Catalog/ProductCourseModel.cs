namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductCourseModel : ProductModelBase
{
    public IReadOnlyList<CourseChapterSummaryModel> Chapters { get; set; } = [];
}
