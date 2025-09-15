using AutoMapper;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;

namespace Eduriam.Application.DTO.Lessons
{
    [AutoMap(typeof(LessonFeedback), ReverseMap = true)]
    public class LessonFeedbackDTO
    {
        public string? Text { get; set; }
        public FeedbackState? State { get; set; }
    }
}
