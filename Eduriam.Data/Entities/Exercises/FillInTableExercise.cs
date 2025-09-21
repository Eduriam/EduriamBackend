namespace Eduriam.Data.Entities.Exercises;

public class FillInTableExercise : Exercise
{
    public string QuestionL2 { get; set; } = default!;
    public string[][] TableRows { get; set; } = default!;
    public int[][] BlankCellCoords { get; set; } = default!;
}
