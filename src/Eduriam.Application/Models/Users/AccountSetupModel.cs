using FluentValidation;
namespace Eduriam.Application.Models.Users;

public class AccountSetupModel
{
    public int? DailyGoal { get; set; }
}

internal sealed class AccountSetupModelValidator : AbstractValidator<AccountSetupModel>
{
    public AccountSetupModelValidator()
    {
        RuleFor(x => x.DailyGoal).NotNull();
    }
}
