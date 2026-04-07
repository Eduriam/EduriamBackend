namespace Eduriam.Application.Models.Courses;

public class PreRequisiteModel
{
    public int Id { get; set; }
    public string CourseName { get; set; } = default!;
    public DateTime? CompletedAt { get; set; }
}

