using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class TournamentGroupConfiguration : IEntityTypeConfiguration<TournamentGroup>
{
    public void Configure(EntityTypeBuilder<TournamentGroup> builder)
    {
        builder.HasOne(x => x.LeagueTournament)
            .WithMany(x => x.Groups)
            .HasForeignKey(x => x.LeagueTournamentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.Tier)
            .IsRequired();

        builder.Property(x => x.GroupIndex)
            .IsRequired();

        builder.HasIndex(x => new { x.LeagueTournamentId, x.Tier, x.GroupIndex })
            .IsUnique();
    }
}
