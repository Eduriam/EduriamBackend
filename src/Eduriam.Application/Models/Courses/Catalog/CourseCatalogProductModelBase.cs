using System.Text.Json.Serialization;
using Eduriam.Application.Models.Courses;

namespace Eduriam.Application.Models.Courses.Catalog;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CourseCatalogCourseModel), CourseCatalogJsonTypes.Course)]
[JsonDerivedType(typeof(CourseCatalogLearningPathModel), CourseCatalogJsonTypes.LearningPath)]
public abstract class CourseCatalogProductModelBase
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public int? UserProgress { get; set; }
    public bool? Enrolled { get; set; }
    public int? UserCertificate { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? LogoId { get; set; }
    public string? ShortDescription { get; set; }
    public bool Premium { get; set; }
    public IReadOnlyList<PreRequisiteModel> Prerequisites { get; set; } = [];
    public int? UpcomingLessonId { get; set; }
}

