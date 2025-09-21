namespace Eduriam.Application.Models;

public class ExerciseAnswerModel
{
    public long ExerciseId { get; set; }
    public long LessonItemId { get; set; }
    public int AnswerRating { get; set; }
}