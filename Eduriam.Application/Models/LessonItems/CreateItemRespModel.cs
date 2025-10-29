using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.LessonItems;

public class CreateItemRespModel
{
    public int Id { get; set; }
    public LessonType? Type { get; set; }
}