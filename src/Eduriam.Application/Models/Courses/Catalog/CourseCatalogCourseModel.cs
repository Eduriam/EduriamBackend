namespace Eduriam.Application.Models.Courses.Catalog;

public class CourseCatalogCourseModel : CourseCatalogProductModelBase
{
    public IReadOnlyList<CourseChapterSummaryModel> Chapters { get; set; } = [];
}
