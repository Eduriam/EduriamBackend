using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Courses;

[AutoMap(typeof(Course))]
public class GetCourseModel
{
    public long Id { get; set; }
    public string Language1 { get; set; } = default!;
    public string Language2 { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
}