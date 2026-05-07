namespace Eduriam.Application.Models.StudySessions;

public class StudySessionModel
{
    public Guid Id { get; set; }
    public List<StudySessionBlockModel> StudyBlocks { get; set; } = [];
}
