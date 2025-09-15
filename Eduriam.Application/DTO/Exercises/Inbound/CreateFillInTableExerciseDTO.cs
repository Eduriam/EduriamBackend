using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Exercises.Inbound
{

    public class CreateFillInTableExerciseDTO : CreateExerciseDTO
    {
        [Required]
        public string? Question { get; set; }
        public string[][] TableRows { get; set; }
        public int[][] BlankCellCoords { get; set; }
    }

}
