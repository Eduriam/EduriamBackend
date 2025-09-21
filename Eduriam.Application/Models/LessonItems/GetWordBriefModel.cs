using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.LessonItems;

[AutoMap(typeof(Word))]
public class GetWordBriefModel
{
    public long Id { get; set; }
    public string? NameL1 { get; set; }
    public string? NameL2 { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? AudioUrl { get; set; }
}