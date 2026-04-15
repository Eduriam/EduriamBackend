using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class LeagueTournamentConfiguration : IEntityTypeConfiguration<LeagueTournament>
{
    public void Configure(EntityTypeBuilder<LeagueTournament> builder)
    {
        builder.Property(x => x.CreatedAtUtc)
            .HasDefaultValueSql("NOW()")
            .IsRequired();

        builder.Property(x => x.StartsAtUtc)
            .IsRequired();

        builder.Property(x => x.EndsAtUtc);

        builder.HasIndex(x => x.StartsAtUtc)
            .IsUnique();
    }
}
