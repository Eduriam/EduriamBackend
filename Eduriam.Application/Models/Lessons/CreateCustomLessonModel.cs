using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Lessons;

[AutoMap(typeof(Lesson), ReverseMap = true)]
public class CreateCustomLessonModel
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    [Ignore]
    public List<CreateLessonNestedItemModel>? Items { get; set; }
}