using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.TestHelpers;

public static class TestDbContextFactory
{
    public static TestAppDbContext CreateInMemory()
        => new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"test_{Guid.NewGuid():N}")
            .Options);

    public static TestAppDbContext CreateInMemorySpy()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"test_{Guid.NewGuid():N}")
            .Options;
        return Substitute.ForPartsOf<TestAppDbContext>(options);
    }
}

