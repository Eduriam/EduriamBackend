using Eduriam.Data.Entities;

namespace Eduriam.Application.Energy;

internal static class UserEnergyPolicy
{
    public const int NormalMaxEnergy = 10;
    public static readonly TimeSpan ResetInterval = TimeSpan.FromHours(20);

    public static bool RefreshIfDue(User user, DateTime utcNow)
    {
        var shouldReset = user.EnergyResetAt is null
            || utcNow - user.EnergyResetAt.Value >= ResetInterval;

        if (!shouldReset)
            return false;

        user.Energy = NormalMaxEnergy;
        user.EnergyResetAt = utcNow;
        return true;
    }

    public static bool HasActivePremiumPeriod(User user, DateTime utcNow)
    {
        if (user.Subscriptions is null || user.Subscriptions.Count == 0)
            return false;

        return user.Subscriptions.Any(s =>
            s.PeriodStart.HasValue
            && s.PeriodEnd.HasValue
            && s.PeriodStart.Value <= utcNow
            && s.PeriodEnd.Value >= utcNow);
    }

    public static bool ClampEnergyForActivePremium(User user, DateTime utcNow)
    {
        if (!HasActivePremiumPeriod(user, utcNow))
            return false;

        if (user.Energy >= NormalMaxEnergy)
            return false;

        user.Energy = NormalMaxEnergy;
        return true;
    }
}
