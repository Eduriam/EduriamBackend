using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.DTO.Auth
{
    public class ResetPasswordDTO
    {
        [Required]
        public string Email { get; set; }
    }
}