using AutoMapper;
using Eduriam.Data.Entities;

namespace Eduriam.Application.DTO.Users
{
    [AutoMap(typeof(LearningStat))]
    public class LearningStatDTO
    {
        public DateTime? Date { get; set; }
        public long Points { get; set; }
    }
}
