using Eduriam.Data.Constants;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Services;
static internal class DataSeeder
{
    public static void SeedData(ModelBuilder builder)
        => SeedRoles(builder);

    private static void SeedRoles(ModelBuilder builder)
        => builder.Entity<Role>()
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
}
