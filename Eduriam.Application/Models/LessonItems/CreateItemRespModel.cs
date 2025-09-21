using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.LessonItems;

[AutoMap(typeof(LessonItem))]
public class CreateItemRespModel
{
    public long Id { get; set; }
    public LessonType? Type { get; set; }
}