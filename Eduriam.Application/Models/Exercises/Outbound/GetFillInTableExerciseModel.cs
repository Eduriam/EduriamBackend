namespace Eduriam.Application.Models.Exercises.Outbound;

public class GetFillInTableExerciseModel : GetExerciseModel
{
    public string Question { get; set; } = default!;
    public string[][] TableRows { get; set; } = default!;
    public int[][] BlankCellCoords { get; set; } = default!;
}