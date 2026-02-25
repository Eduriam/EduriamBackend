using System.ComponentModel.DataAnnotations;

namespace Eduriam.Api.Areas.Cms.Models;

public class AddAtomToLessonModel
{
    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "OrderInLesson must be a non-negative number.")]
    public int OrderInLesson { get; set; }
}
