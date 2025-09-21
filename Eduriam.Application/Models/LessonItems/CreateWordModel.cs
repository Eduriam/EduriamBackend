using AutoMapper;
using Eduriam.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.LessonItems;

[AutoMap(typeof(Word), ReverseMap = true)]
public class CreateWordModel
{
    [Required]
    public string NameL1 { get; set; } = default!;
    [Required]
    public string NameL2 { get; set; } = default!;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? AudioUrl { get; set; }
    public List<CreateWordExampleModel>? Examples { get; set; }
}