using Eduriam.Application.Models.Subscriptions;
using Stripe;

namespace Eduriam.Application.Services.Contracts;

public interface ISubscriptionService
{
    Task<GetSubscriptionModel> CancelSubscription(CancelSubscriptionModel cancelSubscriptionModel);
    Task<GetSubscriptionModel> GetSubscription();
    Task<CreateSubscriptionRespModel> StartSubscription();
    Task StartTrial();
    Task UpdateStatus(Subscription subscription);
}