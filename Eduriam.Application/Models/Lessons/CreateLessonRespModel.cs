using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Lessons;

[AutoMap(typeof(Lesson))]
public class CreateLessonRespModel
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public LessonType? Type { get; set; }
    public LessonLevel? Level { get; set; }
    public double? OrderOnMap { get; set; }
    public bool IsCustom { get; set; }
    public int? CourseId { get; set; }
    public string? AuthorId { get; set; }
}