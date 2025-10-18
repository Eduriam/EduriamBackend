using Eduriam.Application.Models.Courses;

namespace Eduriam.Application.Models.Users;

public class GetUserModel
{
    public int Id { get; set; }
    public string Username { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ProfileImageUrl { get; set; }
    public string? Role { get; set; }
    public int Streak { get; set; }
    public int Balance { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public DateTime? LastSessionDate { get; set; }
    public bool AccountInitialized { get; set; }
    public GetCourseModel? SelectedCourse { get; set; }
}