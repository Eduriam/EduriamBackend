using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Atoms;

public class AtomAddToLessonModel
{
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "OrderInLesson must be a non-negative number.")]
    public int OrderInLesson { get; set; }
}
