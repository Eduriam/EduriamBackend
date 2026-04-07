using Eduriam.Application.Models.Users;
using FluentValidation;

namespace Eduriam.Application.Validators.Users;

public class AccountSetupModelValidator : AbstractValidator<AccountSetupModel>
{
    public AccountSetupModelValidator()
    {
        RuleFor(x => x.DailyGoal).NotNull();
    }
}

