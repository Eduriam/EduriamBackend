namespace Eduriam.Application.Models.Topics;

public class TopicRespModel
{
    public int Id {  get; set; }
    public string? Name { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool Enabled { get; set; } = false;
}