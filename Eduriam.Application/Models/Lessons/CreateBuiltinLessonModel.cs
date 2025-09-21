using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Lessons;

[AutoMap(typeof(Lesson), ReverseMap = true)]
public class CreateBuiltinLessonModel
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public LessonType? Type { get; set; }
    public LessonLevel? Level { get; set; }
    public string? BackgroundImageUrl { get; set; }
    public string? VideoId { get; set; }
    public string? Icon { get; set; }
    public double? OrderOnMap { get; set; }
    [Ignore]
    public List<CreateLessonNestedItemModel>? Items { get; set; }
}