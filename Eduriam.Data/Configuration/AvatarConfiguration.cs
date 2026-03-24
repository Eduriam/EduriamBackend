using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class AvatarConfiguration : IEntityTypeConfiguration<Avatar>
{
    public void Configure(EntityTypeBuilder<Avatar> builder)
    {
        builder.HasOne(a => a.User)
            .WithOne(u => u.Avatar)
            .HasForeignKey<Avatar>(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
