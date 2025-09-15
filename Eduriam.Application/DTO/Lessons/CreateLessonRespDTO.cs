using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.Lessons
{
    [AutoMap(typeof(Lesson))]
    public class CreateLessonRespDTO
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public LessonType? Type { get; set; }
        public LessonLevel? Level { get; set; }
        public double? OrderOnMap { get; set; }
        public bool IsCustom { get; set; }
        public long? CourseId { get; set; }
        public string? AuthorId { get; set; }
    }
}
