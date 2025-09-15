using System.Text.Json.Serialization;

namespace Eduriam.Application.DTO.Exercises.Inbound
{
    [JsonDerivedType(typeof(CreateBuildWordExerciseDTO))]
    [JsonDerivedType(typeof(CreateFillInSentenceExerciseDTO))]
    [JsonDerivedType(typeof(CreateFillInTableExerciseDTO))]
    [JsonDerivedType(typeof(CreateListeningExerciseDTO))]
    [JsonDerivedType(typeof(CreateReadAloudExerciseDTO))]
    [JsonDerivedType(typeof(CreateReadingExerciseDTO))]
    [JsonDerivedType(typeof(CreateRepeatAudioExerciseDTO))]
    [JsonDerivedType(typeof(CreateShortListeningExerciseDTO))]
    [JsonDerivedType(typeof(CreateSpeechExerciseDTO))]
    [JsonDerivedType(typeof(CreateTextExerciseDTO))]
    public class CreateExerciseDTO
    {
        public long EstimatedTimeMs { get; set; }
    }
}
