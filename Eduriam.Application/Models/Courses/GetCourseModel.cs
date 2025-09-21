using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Courses;

public class GetCourseModel
{
    public int Id { get; set; }
    public string Language1 { get; set; } = default!;
    public string Language2 { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public bool IsEnrolled { get; set; }
}