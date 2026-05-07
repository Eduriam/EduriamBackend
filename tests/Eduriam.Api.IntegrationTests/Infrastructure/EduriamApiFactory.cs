using Eduriam.Application.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Eduriam.Api.IntegrationTests.TestDoubles;

namespace Eduriam.Api.IntegrationTests.Infrastructure;

public sealed class EduriamApiFactory : WebApplicationFactory<Program>
{
    private readonly string _connectionString;

    public TestEmailService TestEmailService { get; } = new();
    public TestPushNotificationService TestPushNotificationService { get; } = new();

    public EduriamApiFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        Environment.SetEnvironmentVariable("AppSecretsJson", null);
        Environment.SetEnvironmentVariable("GoogleAuthJson", null);

        Environment.SetEnvironmentVariable("ConnectionStrings__eduriamdb", _connectionString);
        Environment.SetEnvironmentVariable("ApiJwt__Key", "eduriam_test_api_jwt_key_eduriam_test_api_jwt_key_12345");
        Environment.SetEnvironmentVariable("CmsApiJwt__Key", "eduriam_test_cms_jwt_key_eduriam_test_cms_jwt_key_12345");
        Environment.SetEnvironmentVariable("InternalApiJwt__Key", "eduriam_test_internal_jwt_key_eduriam_test_internal_jwt_key_12345");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IEmailService>();
            services.AddSingleton<IEmailService>(TestEmailService);

            services.RemoveAll<IPushNotificationService>();
            services.AddSingleton<IPushNotificationService>(TestPushNotificationService);
        });
    }
}
