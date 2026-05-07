using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class TournamentGroupUserConfiguration : IEntityTypeConfiguration<TournamentGroupUser>
{
    public void Configure(EntityTypeBuilder<TournamentGroupUser> builder)
    {
        builder.HasOne(x => x.LeagueTournament)
            .WithMany()
            .HasForeignKey(x => x.LeagueTournamentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.TournamentGroup)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.TournamentGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(x => x.TournamentGroupUsers)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.JoinedAtUtc)
            .IsRequired();

        builder.Property(x => x.Score)
            .HasDefaultValue(0)
            .IsRequired();

        builder.Property(x => x.DemotionRiskNotificationSentAt);

        builder.HasIndex(x => new { x.LeagueTournamentId, x.UserId })
            .IsUnique();

        builder.HasIndex(x => new { x.TournamentGroupId, x.ResultRank });
    }
}
