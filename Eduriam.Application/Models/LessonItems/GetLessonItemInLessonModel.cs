using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.LessonItems;

public class GetLessonItemInLessonModel
{
    public int Id { get; set; }
    public LessonType? Type { get; set; }
}