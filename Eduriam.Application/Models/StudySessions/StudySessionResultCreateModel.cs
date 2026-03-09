using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.StudySessions;

public class StudySessionResultCreateModel
{
    [Required]
    public List<AtomProgressCreateModel> AtomProgress { get; set; } = [];
}
