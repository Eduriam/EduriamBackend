using Eduriam.Data.Configs;
using Eduriam.Data.Entities.Enums;
using Eduriam.Data.Entities.Relations;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eduriam.Data.Entities
{
    [EntityTypeConfiguration(typeof(LessonItemConfiguration))]
    [Table("LessonItem")]
    public class LessonItem : EntityBase
    {
        public LessonType Type { get; set; }
        public List<Lesson> Lessons { get; set; } = new();
        public List<LessonItemLesson> LessonItemLessons { get; set; } = new();
        public List<User> Users { get; set; } = new();
        public List<UserLessonItem> UserLessonItems { get; set; } = new();
        public List<Exercise> Exercises { get; set; } = new();
        public List<LearningStep> LearningSteps { get; set; } = new();
    }
}
