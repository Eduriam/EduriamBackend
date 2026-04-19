using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Eduriam.Data.Configuration;

public class ExternalApiClientConfiguration : IEntityTypeConfiguration<ExternalApiClient>
{
    public void Configure(EntityTypeBuilder<ExternalApiClient> builder)
    {
        builder.Property(x => x.Type)
            .IsRequired();
        builder.Property(x => x.ClientId)
            .IsRequired();
        builder.Property(x => x.ClientSecret)
            .IsRequired();
        builder.Property(x => x.Name)
            .IsRequired();
        builder.Property(x => x.ExpirationDate)
            .IsRequired();
    }
}
