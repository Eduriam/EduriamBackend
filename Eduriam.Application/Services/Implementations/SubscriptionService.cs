using Microsoft.Extensions.Options;
using Stripe;
using Eduriam.Data.Entities;
using Eduriam.Application.Models.Subscriptions;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Constants;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class SubscriptionService(AppDbContext dbContext, ICurrentUserContext userContext,
    UserManager<User> userManager, IOptions<SubscriptionOptions> configuration) : ISubscriptionService
{
    private readonly SubscriptionOptions _configuration = configuration.Value;

    public async Task<CreateSubscriptionRespModel> StartSubscriptionAsync()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var user = await dbContext.Users
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);

        if (user is null)
            throw new NotFoundException("User not found.");

        var responseModel = (user.Subscription?.Status) switch
        {
            null or SubscriptionStatus.Incomplete or SubscriptionStatus.Canceled or SubscriptionStatus.Unpaid => CreateNewSubscription(user),
            SubscriptionStatus.Trialing => SubscribeDuringTrial(user),
            SubscriptionStatus.Paused => ResumeAfterTrial(user),
            _ => throw new HandledException("Oops, it seems you already have a subscription in progress.")
        };

        await dbContext.SaveChangesAsync();
        return responseModel;
    }

    public async Task StartTrialAsync()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var user = await dbContext.Users
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);
        
        if (user?.Subscription != null)
            throw new HandledException("You are not eligible for a trial period anymore.");

        var customerId = CreateCustomer(user!);
        user!.Subscription = new Data.Entities.Subscription { StripeCustomerId = customerId };

        var options = new SubscriptionCreateOptions
        {
            Customer = customerId,
            Items = new List<SubscriptionItemOptions> { new() { Price = _configuration.PriceId } },
            TrialPeriodDays = _configuration.TrialDays,
            TrialSettings = new() { EndBehavior = new() { MissingPaymentMethod = "pause" } },
            PaymentSettings = new() { SaveDefaultPaymentMethod = "on_subscription" },
            PaymentBehavior = "default_incomplete"
        };

        var subscriptionService = new Stripe.SubscriptionService();
        try
        {
            var subscription = await subscriptionService.CreateAsync(options);
            user.Subscription.StripeSubscriptionId = subscription.Id;
            user.Subscription.Status = ParseSubscriptionStatus(subscription.Status);

            await dbContext.SaveChangesAsync();
        }
        catch (StripeException)
        {
            throw new InternalServerErrorException("Failed to create subscription.");
        }
    }

    public async Task<GetSubscriptionModel> CancelSubscriptionAsync(CancelSubscriptionModel cancelSubscriptionModel)
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var service = new Stripe.SubscriptionService();
        var user = await dbContext.Users
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);
        
        if (user?.Subscription == null)
            throw new HandledException("You have no active subscription.");

        var options = new SubscriptionUpdateOptions
        {
            CancelAtPeriodEnd = true
        };
        
        if (cancelSubscriptionModel.UnsubscribeReason != null)
            options.CancellationDetails = new() { Comment = cancelSubscriptionModel.UnsubscribeReason };

        var subscription = await service.UpdateAsync(user.Subscription.StripeSubscriptionId, options);
        user.Subscription.StripeSubscriptionId = subscription.Id;
        user.Subscription.Status = SubscriptionStatus.ScheduledToCancel;

        await dbContext.SaveChangesAsync();
        return new GetSubscriptionModel 
        { 
            Status = user.Subscription.Status, 
            CurrentPeriodEnd = subscription.Items?.Data?.FirstOrDefault()?.CurrentPeriodEnd 
        };
    }

    public async Task<GetSubscriptionModel> GetSubscriptionAsync()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var service = new Stripe.SubscriptionService();
        var user = await dbContext.Users
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);
        
        if (user.Subscription == null)
            throw new HandledException("You have no active subscription.");

        var subscription = await service.GetAsync(user.Subscription.StripeSubscriptionId);
        return new GetSubscriptionModel 
        { 
            Status = user.Subscription.Status, 
            CurrentPeriodEnd = subscription.Items?.Data?.FirstOrDefault()?.CurrentPeriodEnd 
        };
    }

    public async Task UpdateStatusAsync(Stripe.Subscription subscription)
    {
        var user = await dbContext.Users
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(u => u.Subscription != null && u.Subscription.StripeSubscriptionId == subscription.Id)
                ?? throw new HandledException("Unknown subscription ID.");
        
        if (user.Subscription.Status == SubscriptionStatus.ScheduledToCancel && subscription.Status != SubscriptionStatusNames.Canceled)
            return;

        var status = ParseSubscriptionStatus(subscription.Status);
        user.Subscription.Status = status;

        if (status == SubscriptionStatus.Active || status == SubscriptionStatus.Trialing)
        {
            await userManager.AddToRoleAsync(user, RoleNames.PremiumUser);
            await userManager.RemoveFromRoleAsync(user, RoleNames.User);
        }
        else if (status == SubscriptionStatus.Unpaid || status == SubscriptionStatus.Canceled || status == SubscriptionStatus.Paused)
        {
            await userManager.RemoveFromRoleAsync(user, RoleNames.PremiumUser);
            await userManager.AddToRoleAsync(user, RoleNames.User);
        }

        await dbContext.SaveChangesAsync();
    }

    private CreateSubscriptionRespModel CreateNewSubscription(User user)
    {
        var service = new Stripe.SubscriptionService();
        var customerId = user.Subscription?.StripeCustomerId ?? CreateCustomer(user);
        
        user.Subscription = new Data.Entities.Subscription { StripeCustomerId = customerId };
        
        var options = new SubscriptionCreateOptions
        {
            Customer = customerId,
            Items = new List<SubscriptionItemOptions> { new() { Price = _configuration.PriceId } },
            PaymentSettings = new() { SaveDefaultPaymentMethod = "on_subscription" },
            PaymentBehavior = "default_incomplete"
        };
        options.AddExpand("latest_invoice.confirmation_secret");
        options.AddExpand("pending_setup_intent");

        try
        {
            var subscription = service.Create(options);
            
            var resp = subscription.PendingSetupIntent != null
                ? new CreateSubscriptionRespModel
                {
                    Type = "setup",
                    ClientSecret = subscription.PendingSetupIntent.ClientSecret,
                }
                : new CreateSubscriptionRespModel
                {
                    Type = "payment",
                    ClientSecret = subscription.LatestInvoice.ConfirmationSecret.ClientSecret,
                };

            user.Subscription.StripeSubscriptionId = subscription.Id;
            user.Subscription.Status = ParseSubscriptionStatus(subscription.Status);

            return resp;
        }
        catch (StripeException)
        {
            throw new InternalServerErrorException("Failed to create subscription.");
        }
    }

    private static CreateSubscriptionRespModel SubscribeDuringTrial(User user)
    {
        var service = new Stripe.SubscriptionService();
        var options = new SubscriptionGetOptions();
        options.AddExpand("latest_invoice.confirmation_secret");
        options.AddExpand("pending_setup_intent");
        
        var subscription = service.Get(user.Subscription.StripeSubscriptionId, options)
            ?? throw new InternalServerErrorException("Failed to load your trialing subscription.");

        var resp = subscription.PendingSetupIntent != null
            ? new CreateSubscriptionRespModel
            {
                Type = "setup",
                ClientSecret = subscription.PendingSetupIntent.ClientSecret,
            }
            : new CreateSubscriptionRespModel();

        user.Subscription.StripeSubscriptionId = subscription.Id;
        user.Subscription.Status = ParseSubscriptionStatus(subscription.Status);

        return resp;
    }

    private static CreateSubscriptionRespModel ResumeAfterTrial(User user)
    {
        var service = new Stripe.SubscriptionService();
        var options = new SubscriptionResumeOptions
        {
            BillingCycleAnchor = SubscriptionBillingCycleAnchor.Now,
        };
        options.AddExpand("latest_invoice.confirmation_secret");
        options.AddExpand("pending_setup_intent");
        
        try
        {
            var subscription = service.Resume(user.Subscription.StripeSubscriptionId, options)
                ?? throw new InternalServerErrorException("Failed to load your trialed subscription.");

            CreateSubscriptionRespModel? resp;
            if (subscription.LatestInvoice != null)
                resp = new CreateSubscriptionRespModel
                {
                    Type = "payment",
                    ClientSecret = subscription.LatestInvoice.ConfirmationSecret.ClientSecret,
                };
            else
                resp = subscription.PendingSetupIntent != null
                    ? new CreateSubscriptionRespModel
                    {
                        Type = "setup",
                        ClientSecret = subscription.PendingSetupIntent.ClientSecret,
                    }
                    : new CreateSubscriptionRespModel();

            user.Subscription.StripeSubscriptionId = subscription.Id;
            user.Subscription.Status = ParseSubscriptionStatus(subscription.Status);

            return resp;
        }
        catch (StripeException)
        {
            throw new InternalServerErrorException("Failed to resume subscription.");
        }
    }

    private static string CreateCustomer(User user)
    {
        var options = new CustomerCreateOptions
        {
            Email = user.Email,
            Name = user.UserName,
        };
        var service = new CustomerService();
        var customer = service.Create(options);
        return customer.Id;
    }

    private static SubscriptionStatus ParseSubscriptionStatus(string stripeStatus) =>
        stripeStatus.ToLower() switch
        {
            SubscriptionStatusNames.Trialing => SubscriptionStatus.Trialing,
            SubscriptionStatusNames.Incomplete => SubscriptionStatus.Incomplete,
            SubscriptionStatusNames.IncompleteExpired => SubscriptionStatus.IncompleteExpired,
            SubscriptionStatusNames.Active => SubscriptionStatus.Active,
            SubscriptionStatusNames.PastDue => SubscriptionStatus.PastDue,
            SubscriptionStatusNames.Canceled => SubscriptionStatus.Canceled,
            SubscriptionStatusNames.Unpaid => SubscriptionStatus.Unpaid,
            SubscriptionStatusNames.Paused => SubscriptionStatus.Paused,
            _ => throw new ArgumentException($"Unknown subscription status: {stripeStatus}")
        };
}
