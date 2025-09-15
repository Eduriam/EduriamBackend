using System.Text.Json.Serialization;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.Exercises.Outbound
{
    [JsonDerivedType(typeof(GetBuildWordExerciseDTO))]
    [JsonDerivedType(typeof(GetFillInSentenceExerciseDTO))]
    [JsonDerivedType(typeof(GetFillInTableExerciseDTO))]
    [JsonDerivedType(typeof(GetListeningExerciseDTO))]
    [JsonDerivedType(typeof(GetReadAloudExerciseDTO))]
    [JsonDerivedType(typeof(GetReadingExerciseDTO))]
    [JsonDerivedType(typeof(GetRepeatAudioExerciseDTO))]
    [JsonDerivedType(typeof(GetShortListeningExerciseDTO))]
    [JsonDerivedType(typeof(GetSpeechExerciseDTO))]
    [JsonDerivedType(typeof(GetTextExerciseDTO))]
    public class GetExerciseDTO
    {
        public long Id { get; set; }
        public string? Type { get; set; }
        public long LessonItemId { get; set; }
        public LessonType? LessonItemType { get; set; }
        public bool IsNew { get; set; } = false;
        public long? LessonId { get; set; }
    }

}
