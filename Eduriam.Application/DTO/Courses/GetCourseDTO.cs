using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.DTO.Courses
{
    [AutoMap(typeof(Course))]

    public class GetCourseDTO
    {
        public long Id { get; set; }
        public string? Language1 { get; set; }
        public string? Language2 { get; set; }
        public string? Name { get; set; }
        public string? ThumbnailUrl { get; set; }
    }
}
