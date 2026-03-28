using System.ComponentModel.DataAnnotations;

namespace Eduriam.Application.Models.Users;

public class AccountSetupModel
{
    [Required]
    public int? DailyGoal { get; set; }
}
