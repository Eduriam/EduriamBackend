using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Courses.Catalog;

public class ProductCourseModel : ProductBaseModel
{
    public override ProductType Type => ProductType.Course;
    public IReadOnlyList<CourseChapterSummaryModel> Chapters { get; set; } = [];
}
