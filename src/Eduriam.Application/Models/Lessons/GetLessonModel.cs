using Eduriam.Application.Models.Atoms;
using Eduriam.Data.Entities;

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
    public double? OrderOnMap { get; set; }
    public List<GetLessonItemInLessonModel> LessonItems { get; set; } = default!;
}
