using Eduriam.Application.Services.Implementations;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Api.Hosting;

internal static class DeploymentClientProvisioning
{
    public static async Task ApplyAsync(AppDbContext database, IConfiguration configuration)
    {
        foreach (var type in new[] { ExternalClientType.Internal, ExternalClientType.Cms })
        {
            var settings = configuration.GetSection($"DeploymentClients:{type}");
            var clientId = settings["ClientId"];
            var secret = settings["ClientSecret"];
            if (string.IsNullOrEmpty(clientId) && string.IsNullOrEmpty(secret))
                continue;

            if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(secret))
                throw new InvalidOperationException($"Both deployment credentials are required for {type}.");

            var client = await database.ExternalApiClients.SingleOrDefaultAsync(
                item => item.ClientId == clientId && item.Type == type);
            if (client is null)
            {
                client = new ExternalApiClient { ClientId = clientId, Type = type, Name = $"Eduriam {type}" };
                database.ExternalApiClients.Add(client);
            }

            client.ClientSecret = ExternalClientsAuthService.HashSecret(secret);
            client.ExpirationDate = DateTime.UtcNow.AddYears(1);
        }

        await database.SaveChangesAsync();
    }
}
