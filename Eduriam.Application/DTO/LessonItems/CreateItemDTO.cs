using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.LessonItems
{
    [AutoMap(typeof(LessonItem), ReverseMap = true)]
    public class CreateItemDTO
    {
        public LessonType Type { get; set; }
    }
}
