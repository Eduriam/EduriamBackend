using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.TestHelpers;

public static class TestDbContextFactory
{
    public static TestAppDbContext CreateInMemory(string databaseNamePrefix)
        => new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{databaseNamePrefix}_{Guid.NewGuid():N}")
            .Options);

    public static TestAppDbContext CreateInMemorySpy(string databaseNamePrefix)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"{databaseNamePrefix}_{Guid.NewGuid():N}")
            .Options;
        return Substitute.ForPartsOf<TestAppDbContext>(options);
    }
}

