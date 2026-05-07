using Eduriam.Data.Enums;

namespace Eduriam.Data;

public static class UserRoleMapping
{
    public static UserRole MapPrimaryRole(IEnumerable<string> roleNames)
    {
        var set = new HashSet<string>(roleNames, StringComparer.Ordinal);
        if (set.Contains(nameof(UserRole.Admin)))
            return UserRole.Admin;
        if (set.Contains(nameof(UserRole.PremiumUser)))
            return UserRole.PremiumUser;
        if (set.Contains(nameof(UserRole.User)))
            return UserRole.User;

        throw new InvalidOperationException("User has no recognized application role.");
    }
}
