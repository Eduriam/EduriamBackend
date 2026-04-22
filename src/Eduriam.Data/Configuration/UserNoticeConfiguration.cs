using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Eduriam.Data.Configuration;

public class UserNoticeConfiguration : IEntityTypeConfiguration<UserNotice>
{
    public void Configure(EntityTypeBuilder<UserNotice> builder)
    {
        var typeConverter = new EnumToStringConverter<NoticeType>();
        builder.Property(x => x.Type)
            .HasMaxLength(UserNotice.TypeMaxLength)
            .HasConversion(typeConverter)
            .IsRequired();
        builder.Property(x => x.PayloadJson)
            .HasColumnType("jsonb")
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();
        builder.Property(x => x.ActiveFrom)
            .IsRequired();

        builder.HasOne(x => x.User)
            .WithMany(u => u.Notices)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.UserId, x.CreatedAt });
    }
}
