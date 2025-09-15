using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Exercises.Inbound
{
    public class CreateShortListeningExerciseDTO : CreateExerciseDTO
    {
        [Required]
        public string? TextL2 { get; set; }
        [Required]
        public string? TextL2AudioUrl { get; set; }
    }

}
