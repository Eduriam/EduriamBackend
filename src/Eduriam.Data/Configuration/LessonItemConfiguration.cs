using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class LessonItemConfiguration : IEntityTypeConfiguration<Atom>
{
    public void Configure(EntityTypeBuilder<Atom> builder)
    {
        builder.Property(a => a.ObjectiveName)
            .IsRequired()
            .HasMaxLength(Atom.ObjectiveNameMaxLength);
    }
}
