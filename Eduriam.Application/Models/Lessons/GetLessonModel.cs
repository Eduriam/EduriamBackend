using AutoMapper;
using AutoMapper.Configuration.Annotations;
using Eduriam.Application.Models.LessonItems;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Lessons;

[AutoMap(typeof(Lesson))]
public class GetLessonModel
{
    public long Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public LessonType? Type { get; set; }
    public LessonLevel? Level { get; set; }
    public string? BackgroundImageUrl { get; set; }
    public string? VideoId { get; set; }
    public string? Icon { get; set; }
    public double? OrderOnMap { get; set; }
    public bool IsCustom { get; set; } = false;
    public bool Visible { get; set; } = false;
    public bool Favorite { get; set; } = false;
    public LessonFeedbackModel? Feedback { get; set; }
    [SourceMember(nameof(Lesson.LessonItems))]
    public List<GetLessonItemInLessonModel> LessonItems { get; set; } = default!;
}