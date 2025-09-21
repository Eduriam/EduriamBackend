using System.Text.Json.Serialization;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Exercises.Outbound;

[JsonDerivedType(typeof(GetBuildWordExerciseModel))]
[JsonDerivedType(typeof(GetFillInSentenceExerciseModel))]
[JsonDerivedType(typeof(GetFillInTableExerciseModel))]
[JsonDerivedType(typeof(GetListeningExerciseModel))]
[JsonDerivedType(typeof(GetReadAloudExerciseModel))]
[JsonDerivedType(typeof(GetReadingExerciseModel))]
[JsonDerivedType(typeof(GetRepeatAudioExerciseModel))]
[JsonDerivedType(typeof(GetShortListeningExerciseModel))]
[JsonDerivedType(typeof(GetSpeechExerciseModel))]
[JsonDerivedType(typeof(GetTextExerciseModel))]
public class GetExerciseModel
{
    public long Id { get; set; }
    public string Type { get; set; } = default!;
    public long LessonItemId { get; set; }
    public LessonType? LessonItemType { get; set; }
    public bool IsNew { get; set; } = false;
    public long? LessonId { get; set; }
}