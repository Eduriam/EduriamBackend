using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.LessonItems
{
    [AutoMap(typeof(LessonItem))]
    public class CreateItemRespDTO
    {
        public long Id { get; set; }
        public LessonType? Type { get; set; }

    }
}
