using System.Text.Json.Serialization;

namespace Eduriam.Application.Models.Courses.Catalog;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CourseCatalogCourseModel), CourseCatalogJsonTypes.Course)]
[JsonDerivedType(typeof(CourseCatalogLearningPathModel), CourseCatalogJsonTypes.LearningPath)]
public abstract class CourseCatalogItemModelBase
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public int? UserProgress { get; set; }
    public bool? Enrolled { get; set; }
    public int? UserCertificate { get; set; }
    public string? Description { get; set; }
    public int? UpcomingLessonId { get; set; }
}
