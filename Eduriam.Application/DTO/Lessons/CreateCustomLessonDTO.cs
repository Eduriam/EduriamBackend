using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Application.DTO.LessonItems;
using Eduriam.Data.Entities;

namespace Eduriam.Application.DTO.Lessons
{
    [AutoMap(typeof(Lesson), ReverseMap = true)]
    public class CreateCustomLessonDTO
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        [Ignore]
        public List<CreateLessonNestedItemDTO> Items { get; set; }
    }
}
