namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductCourseModel : ProductBaseModel
{
    public IReadOnlyList<CourseChapterSummaryModel> Chapters { get; set; } = [];
}
