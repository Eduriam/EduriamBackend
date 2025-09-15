using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.DTO.Lessons
{
    [AutoMap(typeof(Lesson))]
    public class GetLessonBriefDTO
    {
        public long Id { get; set; }
        public string? Name { get; set; }
    }
}
