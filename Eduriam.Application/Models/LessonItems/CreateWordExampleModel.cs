using AutoMapper;
using Eduriam.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.LessonItems;

[AutoMap(typeof(WordExample), ReverseMap = true)]
public class CreateWordExampleModel
{
    [Required]
    public string TextL1 { get; set; } = default!;
    [Required]
    public string TextL2 { get; set; } = default!;
    public string? AudioUrl { get; set; }
}