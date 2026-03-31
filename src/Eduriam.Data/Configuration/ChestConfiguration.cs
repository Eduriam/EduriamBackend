using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ChestConfiguration : IEntityTypeConfiguration<Chest>
{
    public void Configure(EntityTypeBuilder<Chest> builder)
    {
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(Chest.NameMaxLength);

        builder.Property(x => x.MinValue)
            .IsRequired();

        builder.Property(x => x.MaxValue)
            .IsRequired();
    }
}

