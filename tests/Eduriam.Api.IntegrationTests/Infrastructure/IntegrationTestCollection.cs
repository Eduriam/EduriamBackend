namespace Eduriam.Api.IntegrationTests.Infrastructure;

[CollectionDefinition(CollectionName, DisableParallelization = true)]
public sealed class IntegrationTestCollection : ICollectionFixture<PostgresContainerFixture>
{
    public const string CollectionName = "IntegrationTests";
}

