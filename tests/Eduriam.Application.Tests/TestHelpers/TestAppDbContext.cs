using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Tests.TestHelpers;

public class TestAppDbContext(DbContextOptions<AppDbContext> options) : AppDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // EF InMemory cannot map JsonDocument (StudyBlock.Content), so tests ignore it to allow model creation.
        builder.Entity<StudyBlock>()
            .Ignore(x => x.Content);
    }
}

