using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Users;

[AutoMap(typeof(User))]
public class GetUserModel
{
    public string Id { get; set; } = default!;
    public string? Username { get; set; }
    public string? Name { get; set; }
    public string? ProfileImageUrl { get; set; }
    public string? Role { get; set; }
    public long? Streak { get; set; }
    public long? Balance { get; set; }
    public long Xp { get; set; }
    public int Level { get; set; }
    public DateTime? LastSessionDate { get; set; }
    public bool AccountInitialized { get; set; }
    [SourceMember(nameof(User.SelectedCourse))]
    public GetCourseModel? SelectedCourse { get; set; }
}