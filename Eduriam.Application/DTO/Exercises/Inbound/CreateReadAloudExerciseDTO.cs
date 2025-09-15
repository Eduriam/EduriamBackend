using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Exercises.Inbound
{

    public class CreateReadAloudExerciseDTO : CreateExerciseDTO
    {
        [Required]
        public string? TextL2 { get; set; }
        public string? ImageUrl { get; set; }
    }

}
