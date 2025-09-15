using Eduriam.Data.Entities.Relations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Eduriam.Data.Entities
{
    [Table("LearningStep")]
    public class LearningStep : EntityBase
    {
        public int ToInterval { get; set; }
        public int ExercisesInSession { get; set; }
        [JsonIgnore]
        public List<Exercise> Exercises { get; set; } = new();
        [JsonIgnore]
        public List<LearningStepExercise> LearningStepExercises { get; set; } = new();
        public long? LessonItemId { get; set; }
        [JsonIgnore]
        public LessonItem? LessonItem { get; set; }
    }
}
