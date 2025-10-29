using System.Text.Json.Serialization;

namespace Eduriam.Application.Models.Exercises.Inbound;

public class CreateExerciseModel
{
    public int EstimatedTimeMs { get; set; }
}