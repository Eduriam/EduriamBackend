using Eduriam.Data.Entities.Relations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eduriam.Data.Entities
{
    [Table("Course")]
    public class Course : EntityBase
    {
        [Required]
        public string? Language1 { get; set; }
        [Required]
        public string? Language2 { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? ThumbnailUrl { get; set; }
        public List<User> Users { get; set; } = new();
        public List<UserCourse> UserCourses { get; set; } = new();
        public List<Topic> Topics { get; set; } = new();
        public List<Lesson> Lessons { get; set; } = new();
    }
}
