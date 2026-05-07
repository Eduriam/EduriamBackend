
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ProductPreferencesConfiguration : IEntityTypeConfiguration<ProductPreferences>
{
    public void Configure(EntityTypeBuilder<ProductPreferences> builder)
    {
        builder.Property(x => x.CodingExperience);
        builder.Property(x => x.AreaOfInterest);
        builder.Property(x => x.UserGoal);

        builder.HasOne(x => x.Preferences)
            .WithOne(x => x.ProductPreferences)
            .HasForeignKey<ProductPreferences>(x => x.PreferenceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
