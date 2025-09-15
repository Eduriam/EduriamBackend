namespace Eduriam.Application.DTO.Exercises.Outbound
{
    public class GetFillInTableExerciseDTO : GetExerciseDTO
    {
        public string? Question { get; set; }
        public string[][] TableRows { get; set; }
        public int[][] BlankCellCoords { get; set; }
    }

}
