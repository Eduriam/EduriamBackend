using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Services;
static internal class DataSeeder
{
    public static void SeedData(ModelBuilder builder)
        => SeedRoles(builder);

    private static void SeedRoles(ModelBuilder builder)
        => builder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "User", NormalizedName = "USER" },
            new Role { Id = 2, Name = "PremiumUser", NormalizedName = "PREMIUMUSER" },
            new Role { Id = 3, Name = "Admin", NormalizedName = "ADMIN" }
            );
}
