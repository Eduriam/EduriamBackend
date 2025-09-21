using Eduriam.Data.Entities.Enums;
using System.Text.Json.Serialization;

namespace Eduriam.Application.Models.LessonItems;

[JsonDerivedType(typeof(GetWordInLessonModel))]
public class GetLessonItemInLessonModel
{
    public long Id { get; set; }
    public LessonType? Type { get; set; }
}