using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.Models.Lessons;

[AutoMap(typeof(LessonFeedback), ReverseMap = true)]
public class LessonFeedbackModel
{
    public string? Text { get; set; }
    public FeedbackState? State { get; set; }
}