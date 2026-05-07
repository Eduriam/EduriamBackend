using Microsoft.Extensions.Options;
using Stripe;
using Eduriam.Data.Entities;
using Eduriam.Application.Models.Subscriptions;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Identity;
using Eduriam.Data.Constants;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Eduriam.Application.Services.Implementations;

public class SubscriptionService(AppDbContext dbContext, ICurrentUserContext userContext,
    UserManager<User> userManager, IOptions<SubscriptionOptions> configuration, ILogger<SubscriptionService> logger) : ISubscriptionService
{
    private readonly SubscriptionOptions _configuration = configuration.Value;

    public async Task<CreateSubscriptionRespModel> StartSubscriptionAsync()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var user = await dbContext.Users
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);

        if (user is null)
            throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var activeSubscription = user.Subscriptions.OrderByDescending(s => s.Id).FirstOrDefault();

        var responseModel = (activeSubscription?.Status) switch
        {
            null or SubscriptionStatus.Incomplete or SubscriptionStatus.Canceled or SubscriptionStatus.Unpaid => await CreateNewSubscriptionAsync(user),
            SubscriptionStatus.Trialing => SubscribeDuringTrial(activeSubscription),
            SubscriptionStatus.Paused => ResumeAfterTrial(activeSubscription),
            _ => throw new HandledException(ErrorCodes.Subscriptions.SubscriptionInProgress)
        };

        await dbContext.SaveChangesAsync();
        return responseModel;
    }

    public async Task<CreateSubscriptionRespModel> StartTrialAsync()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var user = await dbContext.Users
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);

        if (user is null)
            throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        if (user.Subscriptions.Count > 0)
            throw new HandledException(ErrorCodes.Subscriptions.TrialNotEligible);

        var customerId = await CreateCustomerAsync(user);
        var newSubscription = new Data.Entities.Subscription { StripeCustomerId = customerId };
        user.Subscriptions.Add(newSubscription);

        var options = new SubscriptionCreateOptions
        {
            Customer = customerId,
            Items = [new() { Price = _configuration.PriceId }],
            TrialPeriodDays = _configuration.TrialDays,
            TrialSettings = new() { EndBehavior = new() { MissingPaymentMethod = "pause" } },
            PaymentSettings = new() { SaveDefaultPaymentMethod = "on_subscription" },
            PaymentBehavior = "default_incomplete"
        };
        options.AddExpand("latest_invoice.confirmation_secret");
        options.AddExpand("pending_setup_intent");

        var subscriptionService = new Stripe.SubscriptionService();
        try
        {
            var subscription = await subscriptionService.CreateAsync(options);
            newSubscription.StripeSubscriptionId = subscription.Id;
            newSubscription.Status = ParseSubscriptionStatus(subscription.Status);
            SyncSubscriptionPeriod(newSubscription, subscription);
            await EnsurePremiumUserRoleAsync(user);

            var resp = subscription.PendingSetupIntent != null
                ? new CreateSubscriptionRespModel
                {
                    Type = "setup",
                    ClientSecret = subscription.PendingSetupIntent.ClientSecret,
                }
                : new CreateSubscriptionRespModel
                {
                    Type = "payment",
                    ClientSecret = subscription.LatestInvoice?.ConfirmationSecret?.ClientSecret,
                };

            await dbContext.SaveChangesAsync();
            return resp;
        }
        catch (StripeException ex)
        {
            logger.LogError(ex,
                "Stripe subscription creation failed. UserId={UserId} PriceId={PriceId} TrialDays={TrialDays} StripeCode={StripeCode} StripeType={StripeType}",
                userContext.UserId,
                _configuration.PriceId,
                _configuration.TrialDays,
                ex.StripeError?.Code,
                ex.StripeError?.Type);
            throw new InternalServerErrorException(ErrorCodes.Subscriptions.SubscriptionCreateFailed, ex);
        }
    }

    public async Task<GetSubscriptionModel> CancelSubscriptionAsync(CancelSubscriptionModel cancelSubscriptionModel)
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var service = new Stripe.SubscriptionService();
        var user = await dbContext.Users
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);

        if (user is null)
            throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var activeSubscription = user.Subscriptions.OrderByDescending(s => s.Id)
            .FirstOrDefault()
                ?? throw new NotFoundException(ErrorCodes.Subscriptions.NoActiveSubscription);

        if (activeSubscription == null)
            throw new NotFoundException(ErrorCodes.Subscriptions.NoActiveSubscription);

        var options = new SubscriptionUpdateOptions
        {
            CancelAtPeriodEnd = true
        };
        
        if (cancelSubscriptionModel.UnsubscribeReason != null)
            options.CancellationDetails = new() { Comment = cancelSubscriptionModel.UnsubscribeReason };

        var subscription = await service.UpdateAsync(activeSubscription.StripeSubscriptionId, options);
        activeSubscription.StripeSubscriptionId = subscription.Id;
        activeSubscription.Status = SubscriptionStatus.ScheduledToCancel;
        await userManager.RemoveFromRoleAsync(user, nameof(UserRole.PremiumUser));
        await userManager.AddToRoleAsync(user, nameof(UserRole.User));

        await dbContext.SaveChangesAsync();
        return new GetSubscriptionModel 
        { 
            Status = activeSubscription.Status, 
            CurrentPeriodEnd = subscription.Items?.Data?.FirstOrDefault()?.CurrentPeriodEnd 
        };
    }

    private async Task EnsurePremiumUserRoleAsync(User user)
    {
        await userManager.AddToRoleAsync(user, nameof(UserRole.PremiumUser));
        await userManager.RemoveFromRoleAsync(user, nameof(UserRole.User));
    }

    private static void SyncSubscriptionPeriod(Data.Entities.Subscription entity, Stripe.Subscription stripeSubscription)
    {
        var item = stripeSubscription.Items?.Data?.FirstOrDefault();
        entity.PeriodStart = item?.CurrentPeriodStart;
        entity.PeriodEnd = item?.CurrentPeriodEnd;
    }

    public async Task<GetSubscriptionModel> GetSubscriptionAsync()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var service = new Stripe.SubscriptionService();
        var user = await dbContext.Users
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);

        if (user is null)
            throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var activeSubscription = user.Subscriptions.OrderByDescending(s => s.Id)
            .FirstOrDefault()
                ?? throw new NotFoundException(ErrorCodes.Subscriptions.NoActiveSubscription);

        if (activeSubscription == null)
            throw new NotFoundException(ErrorCodes.Subscriptions.NoActiveSubscription);

        var subscription = await service.GetAsync(activeSubscription.StripeSubscriptionId);
        return new GetSubscriptionModel 
        { 
            Status = activeSubscription.Status, 
            CurrentPeriodEnd = subscription.Items?.Data?.FirstOrDefault()?.CurrentPeriodEnd 
        };
    }

    private async Task EnsureUserRolesMatchSubscriptionStatusAsync(User user, SubscriptionStatus status)
    {
        if (status == SubscriptionStatus.Active || status == SubscriptionStatus.Trialing)
        {
            await EnsurePremiumUserRoleAsync(user);
            return;
        }

        if (status == SubscriptionStatus.Unpaid || status == SubscriptionStatus.Canceled || status == SubscriptionStatus.Paused)
        {
            await userManager.RemoveFromRoleAsync(user, nameof(UserRole.PremiumUser));
            await userManager.AddToRoleAsync(user, nameof(UserRole.User));
        }
    }

    public async Task UpdateStatusAsync(Stripe.Subscription subscription)
    {
        var user = await dbContext.Users
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(u => u.Subscriptions.Any(s => s.StripeSubscriptionId == subscription.Id))
                ?? throw new HandledException(ErrorCodes.Subscriptions.UnknownSubscriptionId);

        var activeSubscription = user.Subscriptions.First(s => s.StripeSubscriptionId == subscription.Id);
        
        if (activeSubscription.Status == SubscriptionStatus.ScheduledToCancel && subscription.Status != SubscriptionStatusNames.Canceled)
            return;

        var status = ParseSubscriptionStatus(subscription.Status);
        activeSubscription.Status = status;
        SyncSubscriptionPeriod(activeSubscription, subscription);
        await EnsureUserRolesMatchSubscriptionStatusAsync(user, status);

        await dbContext.SaveChangesAsync();
    }

    private async Task<CreateSubscriptionRespModel> CreateNewSubscriptionAsync(User user)
    {
        var service = new Stripe.SubscriptionService();
        var latestSubscription = user.Subscriptions.OrderByDescending(s => s.Id)
            .FirstOrDefault()
                ?? throw new NotFoundException(ErrorCodes.Subscriptions.NoActiveSubscription);
        var customerId = latestSubscription?.StripeCustomerId ?? await CreateCustomerAsync(user);

        var newSubscription = new Data.Entities.Subscription
        {
            StripeCustomerId = customerId
        };

        user.Subscriptions.Add(newSubscription);

        var options = new SubscriptionCreateOptions
        {
            Customer = customerId,
            Items = [new() { Price = _configuration.PriceId }],
            PaymentSettings = new() { SaveDefaultPaymentMethod = "on_subscription" },
            PaymentBehavior = "default_incomplete"
        };
        options.AddExpand("latest_invoice.confirmation_secret");
        options.AddExpand("pending_setup_intent");

        try
        {
            var subscription = await service.CreateAsync(options);

            var resp = subscription.PendingSetupIntent != null
                ? new CreateSubscriptionRespModel
                {
                    Type = "setup",
                    ClientSecret = subscription.PendingSetupIntent.ClientSecret,
                }
                : new CreateSubscriptionRespModel
                {
                    Type = "payment",
                    ClientSecret = subscription.LatestInvoice?.ConfirmationSecret?.ClientSecret,
                };

            newSubscription.StripeSubscriptionId = subscription.Id;
            newSubscription.Status = ParseSubscriptionStatus(subscription.Status);

            return resp;
        }
        catch (StripeException ex)
        {
            logger.LogError(ex,
                "Stripe subscription creation failed. UserId={UserId} PriceId={PriceId} StripeCode={StripeCode} StripeType={StripeType} StripeMessage={StripeMessage}",
                userContext.UserId,
                _configuration.PriceId,
                ex.StripeError?.Code,
                ex.StripeError?.Type,
                ex.StripeError?.Message);
            throw new InternalServerErrorException(ErrorCodes.Subscriptions.SubscriptionCreateFailed, ex);
        }
    }

    private static CreateSubscriptionRespModel SubscribeDuringTrial(Data.Entities.Subscription activeSubscription)
    {
        var service = new Stripe.SubscriptionService();
        var options = new SubscriptionGetOptions();
        options.AddExpand("latest_invoice.confirmation_secret");
        options.AddExpand("pending_setup_intent");
        
        var subscription = service.Get(activeSubscription.StripeSubscriptionId, options)
            ?? throw new InternalServerErrorException(ErrorCodes.Subscriptions.SubscriptionLoadTrialingFailed);

        var resp = subscription.PendingSetupIntent != null
            ? new CreateSubscriptionRespModel
            {
                Type = "setup",
                ClientSecret = subscription.PendingSetupIntent.ClientSecret,
            }
            : new CreateSubscriptionRespModel
            {
                Type = "payment",
                ClientSecret = subscription.LatestInvoice?.ConfirmationSecret?.ClientSecret,
            };

        activeSubscription.StripeSubscriptionId = subscription.Id;
        activeSubscription.Status = ParseSubscriptionStatus(subscription.Status);

        return resp;
    }

    private static CreateSubscriptionRespModel ResumeAfterTrial(Data.Entities.Subscription activeSubscription)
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
            var subscription = service.Resume(activeSubscription.StripeSubscriptionId, options)
                ?? throw new InternalServerErrorException(ErrorCodes.Subscriptions.SubscriptionLoadTrialedFailed);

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

            activeSubscription.StripeSubscriptionId = subscription.Id;
            activeSubscription.Status = ParseSubscriptionStatus(subscription.Status);

            return resp;
        }
        catch (StripeException)
        {
            throw new InternalServerErrorException(ErrorCodes.Subscriptions.SubscriptionResumeFailed);
        }
    }

    private static async Task<string> CreateCustomerAsync(User user)
    {
        var options = new CustomerCreateOptions
        {
            Email = user.Email,
            Name = user.UserName,
        };
        var service = new CustomerService();
        var customer = await service.CreateAsync(options);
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
