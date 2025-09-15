using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Eduriam.Data.Entities
{
    [Table("LearningStat")]
    public class LearningStat : EntityBase
    {
        [DataType(DataType.Date)]
        [Column(TypeName = "Date")]
        public DateTime Date { get; set; }
        public long Points { get; set; } = 0;
        [JsonIgnore]
        public string? UserId { get; set; }
        [JsonIgnore]
        public User? User { get; set; }
    }
}
