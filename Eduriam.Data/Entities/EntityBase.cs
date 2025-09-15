using System.ComponentModel.DataAnnotations;

namespace Eduriam.Data.Entities
{
    public abstract class EntityBase

    {
        [Key]
        public long Id { get; set; }
    }
}
