using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Exercises.Inbound
{
    public class CreateBuildWordExerciseDTO : CreateExerciseDTO
    {
        [Required]
        public string? WordL1 { get; set; }
        [Required]
        public string? WordL2 { get; set; }
        public string[] Letters { get; set; }
        public string? ImageUrl { get; set; }
        public string? WordL2AudioUrl { get; set; }
    }

}
