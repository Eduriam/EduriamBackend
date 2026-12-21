using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Options;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class StripeSubscriptionWebhookServiceTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ProcessAsync_WhenSigningSecretMissing_RejectsWebhook(string? signingSecret)
    {
        var subscriptionService = Substitute.For<ISubscriptionService>();
        var service = new StripeSubscriptionWebhookService(
            subscriptionService,
            Microsoft.Extensions.Options.Options.Create(new SubscriptionOptions { WebhookSecret = signingSecret! }),
            NullLogger<StripeSubscriptionWebhookService>.Instance);

        var act = () => service.ProcessAsync("{}", "invalid");

        var exception = await act.Should().ThrowAsync<HandledException>();
        exception.Which.Code.Should().Be(ErrorCodes.Subscriptions.StripeWebhookInvalid);
        subscriptionService.ReceivedCalls().Should().BeEmpty();
    }
}
