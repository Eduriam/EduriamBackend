using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.LessonItems;

public class CreateItemModel
{
    public LessonType Type { get; set; }
}