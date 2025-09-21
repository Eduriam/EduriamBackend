using Eduriam.Data.Entities.Enums;
using System.Text.Json.Serialization;

namespace Eduriam.Application.Models.LessonItems;

public class GetLessonItemInLessonModel
{
    public int Id { get; set; }
    public LessonType? Type { get; set; }
}