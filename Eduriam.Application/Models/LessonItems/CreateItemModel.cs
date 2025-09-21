using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.LessonItems;

[AutoMap(typeof(LessonItem), ReverseMap = true)]
public class CreateItemModel
{
    public LessonType Type { get; set; }
}