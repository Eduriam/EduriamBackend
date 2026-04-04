namespace Eduriam.Application.Models.Courses.Catalog;

public class CourseCatalogCourseModel : CourseCatalogItemModelBase
{
    public IReadOnlyList<CourseChapterSummaryModel> Chapters { get; set; } = [];
}
