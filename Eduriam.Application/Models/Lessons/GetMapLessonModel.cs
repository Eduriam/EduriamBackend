using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Lessons;

[AutoMap(typeof(Lesson))]
public class GetMapLessonModel
{
    public long Id { get; set; }
    public string? Name { get; set; }
    public LessonType? Type { get; set; }
    public LessonLevel? Level { get; set; }
    public string? Icon { get; set; }
    public double? OrderOnMap { get; set; }
    public bool IsActive { get; set; } = false;
}