using System.Text.Json.Serialization;

namespace Eduriam.Application.Models.Exercises.Inbound;

[JsonDerivedType(typeof(CreateBuildWordExerciseModel))]
[JsonDerivedType(typeof(CreateFillInSentenceExerciseModel))]
[JsonDerivedType(typeof(CreateFillInTableExerciseModel))]
[JsonDerivedType(typeof(CreateListeningExerciseModel))]
[JsonDerivedType(typeof(CreateReadAloudExerciseModel))]
[JsonDerivedType(typeof(CreateReadingExerciseModel))]
[JsonDerivedType(typeof(CreateRepeatAudioExerciseModel))]
[JsonDerivedType(typeof(CreateShortListeningExerciseModel))]
[JsonDerivedType(typeof(CreateSpeechExerciseModel))]
[JsonDerivedType(typeof(CreateTextExerciseModel))]
public class CreateExerciseModel
{
    public long EstimatedTimeMs { get; set; }
}