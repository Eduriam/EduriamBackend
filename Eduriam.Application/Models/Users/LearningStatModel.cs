using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Models.Users;

public class LearningStatModel
{
    public DateTime? Date { get; set; }
    public int Points { get; set; }
}