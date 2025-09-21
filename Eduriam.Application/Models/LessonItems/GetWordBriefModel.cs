using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.LessonItems;

public class GetWordBriefModel
{
    public int Id { get; set; }
    public string? NameL1 { get; set; }
    public string? NameL2 { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? AudioUrl { get; set; }
}