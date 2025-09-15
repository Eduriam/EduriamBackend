using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Users
{
    public class ChangeEmailDTO
    {
        [Required]
        public string? NewEmail { get; set; }
    }
}
