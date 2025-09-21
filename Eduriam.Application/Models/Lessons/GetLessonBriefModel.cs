using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Lessons;

[AutoMap(typeof(Lesson))]
public class GetLessonBriefModel
{
    public long Id { get; set; }
    public string Name { get; set; } = default!;
}