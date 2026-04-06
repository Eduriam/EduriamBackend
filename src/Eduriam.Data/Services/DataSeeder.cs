using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Services;
internal static class DataSeeder
{
    public static ModelBuilder Seed(this ModelBuilder builder)
        => builder.SeedRoles()
            .SeedChests();

    private static ModelBuilder SeedRoles(this ModelBuilder builder)
    {
        builder.Entity<Role>()
            .HasData(
                new Role
                {
                    Id = 1,
                    Name = nameof(UserRole.User),
                    NormalizedName = nameof(UserRole.User).ToUpperInvariant(),
                    ConcurrencyStamp = "79512724-002f-48dd-a350-e2c9da58c16e"
                },
                new Role
                {
                    Id = 2,
                    Name = nameof(UserRole.PremiumUser),
                    NormalizedName = nameof(UserRole.PremiumUser).ToUpperInvariant(),
                    ConcurrencyStamp = "b4c54af3-d853-4b4f-a1aa-edbb4b1c2a48"
                },
                new Role
                {
                    Id = 3,
                    Name = nameof(UserRole.Admin),
                    NormalizedName = nameof(UserRole.Admin).ToUpperInvariant(),
                    ConcurrencyStamp = "0445887c-fe78-447d-8543-cfab7c52be9b"
                }
            );
        return builder;
    }

    private static ModelBuilder SeedChests(this ModelBuilder builder)
    {
        builder.Entity<Chest>()
            .HasData(new Chest
            {
                Id = 1,
                Name = "Basic chest",
                MinValue = 10,
                MaxValue = 25
            });

        return builder;
    }
}
