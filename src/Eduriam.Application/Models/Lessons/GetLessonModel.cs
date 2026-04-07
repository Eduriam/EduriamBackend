using Eduriam.Application.Models.Atoms;

namespace Eduriam.Application.Models.Lessons;

public class GetLessonModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string ThumbnailUrl { get; set; } = default!;
    public string? BackgroundImageUrl { get; set; }
    public string? VideoId { get; set; }
    public string? Icon { get; set; }
    public int? OrderOnMap { get; set; }
    public List<GetLessonItemInLessonModel> LessonItems { get; set; } = default!;
}
