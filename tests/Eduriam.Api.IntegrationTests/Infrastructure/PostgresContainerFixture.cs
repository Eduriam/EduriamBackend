using DotNet.Testcontainers.Builders;
using Testcontainers.PostgreSql;

namespace Eduriam.Api.IntegrationTests.Infrastructure;

public sealed class PostgresContainerFixture : IAsyncLifetime
{
    private PostgreSqlContainer? _container;

    public bool IsAvailable { get; private set; } = true;
    public string? UnavailableReason { get; private set; }

    public string ConnectionString
        => _container?.GetConnectionString() ?? throw new InvalidOperationException("Postgres container is not started yet.");

    public async Task InitializeAsync()
    {
        var dbName = $"eduriam_test_{Guid.NewGuid():N}";

        try
        {
            _container = new PostgreSqlBuilder("postgres:16-alpine")
                .WithDatabase(dbName)
                .WithUsername("postgres")
                .WithPassword("postgres")
                .Build();

            await _container.StartAsync();
            IsAvailable = true;
        }
        catch (DockerUnavailableException ex)
        {
            IsAvailable = false;
            UnavailableReason = $"Docker unavailable, skipping integration tests. {ex.Message}";
        }
    }

    public async Task DisposeAsync()
    {
        if (_container is null)
            return;

        await _container.DisposeAsync();
    }
}

