using Eduriam.Data.Entities.Enums;
using System.Text.Json.Serialization;

namespace Eduriam.Application.DTO.LessonItems
{
    [JsonDerivedType(typeof(GetWordInLessonDTO))]
    public class GetLessonItemInLessonDTO
    {
        public long Id { get; set; }
        public LessonType? Type { get; set; }
    }
}
