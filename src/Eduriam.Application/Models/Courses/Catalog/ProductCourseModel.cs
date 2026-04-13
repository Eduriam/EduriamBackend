namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductCourseModel : ProductlBaseModel
{
    public IReadOnlyList<CourseChapterSummaryModel> Chapters { get; set; } = [];
}
