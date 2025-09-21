using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Users;

[AutoMap(typeof(LearningStat))]
public class LearningStatModel
{
    public DateTime? Date { get; set; }
    public long Points { get; set; }
}