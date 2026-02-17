using Eduriam.Data.Constants;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Services;
internal static class DataSeeder
{
    public static ModelBuilder Seed(this ModelBuilder builder)
        => builder.SeedRoles();

    private static ModelBuilder SeedRoles(this ModelBuilder builder)
    {
        builder.Entity<Role>()
            .HasData(
                new Role
                {
                    Id = 1,
                    Name = RoleNames.User,
                    NormalizedName = RoleNames.User.ToUpper()
                },
                new Role
                {
                    Id = 2,
                    Name = RoleNames.PremiumUser,
                    NormalizedName = RoleNames.PremiumUser.ToUpper()
                },
                new Role
                {
                    Id = 3,
                    Name = RoleNames.Admin,
                    NormalizedName = RoleNames.Admin.ToUpper()
                }
            );
        return builder;
    }
}
