using Eduriam.Application.Models.Subscriptions;
using Stripe;

namespace Eduriam.Application.Services;

public interface ISubscriptionService
{
    Task<GetSubscriptionModel> CancelSubscriptionAsync(CancelSubscriptionModel cancelSubscriptionModel);
    Task<GetSubscriptionModel> GetSubscriptionAsync();
    Task<CreateSubscriptionRespModel> StartSubscriptionAsync();
    Task<CreateSubscriptionRespModel> StartTrialAsync();
    Task UpdateStatusAsync(Subscription subscription);
}