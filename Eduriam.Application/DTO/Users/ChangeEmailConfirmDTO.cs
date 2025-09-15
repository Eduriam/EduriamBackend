using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Users
{
    public class ChangeEmailConfirmDTO
    {
        [Required]
        public string? Token { get; set; }
        [Required]
        public string? OldEmail { get; set; }
        [Required]
        public string? NewEmail { get; set; }
    }
}
