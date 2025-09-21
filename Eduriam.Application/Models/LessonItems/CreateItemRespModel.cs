using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.LessonItems;

public class CreateItemRespModel
{
    public int Id { get; set; }
    public LessonType? Type { get; set; }
}