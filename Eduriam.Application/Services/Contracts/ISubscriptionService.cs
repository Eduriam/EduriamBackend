using Eduriam.Application.Models.Subscriptions;
using Stripe;

namespace Eduriam.Application.Services.Contracts;

public interface ISubscriptionService
{
    Task<GetSubscriptionModel> CancelSubscriptionAsync(CancelSubscriptionModel cancelSubscriptionModel);
    Task<GetSubscriptionModel> GetSubscriptionAsync();
    Task<CreateSubscriptionRespModel> StartSubscriptionAsync();
    Task StartTrialAsync();
    Task UpdateStatusAsync(Subscription subscription);
}