using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class StudyReminderDeliveryConfiguration : IEntityTypeConfiguration<StudyReminderDelivery>
{
    public void Configure(EntityTypeBuilder<StudyReminderDelivery> builder)
    {
        builder.Property(x => x.UserId)
            .IsRequired();
        builder.Property(x => x.LocalDate)
            .IsRequired();
        builder.Property(x => x.ReminderType)
            .IsRequired();
        builder.Property(x => x.DeliveredAt)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(x => x.StudyReminderDeliveries)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Required for reminder job idempotency; InsertDeliveriesQuery relies on this unique conflict target.
        builder.HasIndex(x => new { x.UserId, x.LocalDate, x.ReminderType })
            .IsUnique();
    }
}
