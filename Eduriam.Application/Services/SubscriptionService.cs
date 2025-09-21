using AutoMapper;
using Microsoft.Extensions.Options;
using Stripe;
using Eduriam.Data.Entities;
using Eduriam.Data.Entities.Enums;
using Eduriam.Application.Models.Subscriptions;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Repositories.Contracts;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Microsoft.AspNetCore.Identity;

namespace Eduriam.Application.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly IUserRepository _userRepository;
    private readonly UserManager<User> _userManager;
    private readonly AppDbContenxt _dbContext;
    private readonly IMapper _mapper;
    private readonly SubscriptionOptions _configuration;

    public SubscriptionService(IUserRepository userRepository, UserManager<User> userManager, AppDbContenxt dbContext, IMapper mapper, IOptions<SubscriptionOptions> configuration)
    {
        _userRepository = userRepository;
        _userManager = userManager;
        _dbContext = dbContext;
        _mapper = mapper;
        _configuration = configuration.Value;
    }

    public async Task<CreateSubscriptionRespModel> StartSubscription()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var user = await _userRepository.GetCurrentUserWithSubscription();
        CreateSubscriptionRespModel responseModel;
        if (user.Subscription == null || user.Subscription.Status == SubscriptionStatus.Incomplete || user.Subscription.Status == SubscriptionStatus.Canceled || user.Subscription.Status == SubscriptionStatus.Unpaid)
        {
            
            responseModel = CreateNewSubscription(user);
        }

        else if (user.Subscription.Status == SubscriptionStatus.Trialing)
        {
            responseModel = SubscribeDuringTrial(user);
        }
        else if (user.Subscription.Status == SubscriptionStatus.Paused)
        {
            responseModel = ResumeAfterTrial(user);
        }
        else
        {
            throw new SubscriptionErrorException("Oops, it seems you already have a subscription in progress.");
        }

        _dbContext.SaveChanges();
        return responseModel;

    }

    public async Task StartTrial()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var user = await _userRepository.GetCurrentUserWithSubscription();
        if (user.Subscription != null)
        {
            throw new SubscriptionErrorException("You are not eligible for a trial period anymore.");
        }

        var customerId = CreateCustomer(user);
        user.Subscription = new Data.Entities.Subscription { StripeCustomerId = customerId };

        var options = new SubscriptionCreateOptions
        {
            Customer = customerId,
            Items = new List<SubscriptionItemOptions> { new() { Price = _configuration.PriceId } },
            TrialPeriodDays = _configuration.TrialDays,
            TrialSettings = new() { EndBehavior = new() { MissingPaymentMethod = "pause" } },
            PaymentSettings = new(){ SaveDefaultPaymentMethod = "on_subscription" },
            PaymentBehavior = "default_incomplete"
        };

        var subscriptionService = new Stripe.SubscriptionService();
        try
        {
            var subscription = subscriptionService.Create(options);
            user.Subscription.StripeSubscriptionId = subscription.Id;
            SubscriptionStatus status = ParseSubscriptionStatus(subscription.Status);
            user.Subscription.Status = status;

            _dbContext.SaveChanges();
        }
        catch (StripeException)
        {
            throw new MyBadException("Failed to create subscription.");
        }
    }

    public async Task<GetSubscriptionModel> CancelSubscription(CancelSubscriptionModel cancelSubscriptionModel)
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var service = new Stripe.SubscriptionService();
        var user = await _userRepository.GetCurrentUserWithSubscription();
        if (user.Subscription != null)
        {
            var options = new SubscriptionUpdateOptions
            {
                CancelAtPeriodEnd = true
                
            };
            if (cancelSubscriptionModel.UnsubscribeReason != null)
            {

                options.CancellationDetails = new() { Comment = cancelSubscriptionModel.UnsubscribeReason };
            }

            var subscription = service.Update(user.Subscription.StripeSubscriptionId, options);
            user.Subscription.StripeSubscriptionId = subscription.Id;
            user.Subscription.Status = SubscriptionStatus.ScheduledToCancel;

            _dbContext.SaveChanges();
            return new GetSubscriptionModel { Status = user.Subscription.Status, CurrentPeriodEnd = subscription.CurrentPeriodEnd };
        }
        else throw new SubscriptionErrorException("You have no active subscription.");

    }

    public async Task<GetSubscriptionModel> GetSubscription()
    {
        StripeConfiguration.ApiKey = _configuration.StripeApiKey;
        var service = new Stripe.SubscriptionService();
        var user = await _userRepository.GetCurrentUserWithSubscription();
        if (user.Subscription != null)
        {
            var subscription = service.Get(user.Subscription.StripeSubscriptionId);
            return new GetSubscriptionModel { Status = user.Subscription.Status, CurrentPeriodEnd = subscription.CurrentPeriodEnd };
        }

        else throw new SubscriptionErrorException("You have no active subscription.");
    }


    public async Task UpdateStatus(Stripe.Subscription subscription)
    {
        var user = await _userRepository.GetUserByStripeSubscriptionId(subscription.Id);
        if (user.Subscription.Status == SubscriptionStatus.ScheduledToCancel && subscription.Status != "canceled")
            return;
        SubscriptionStatus status = ParseSubscriptionStatus(subscription.Status);
        user.Subscription.Status = status;
        
        if (status == SubscriptionStatus.Active || status == SubscriptionStatus.Trialing)
        {
            await _userManager.AddToRoleAsync(user, "PREMIUM_USER");
            await _userManager.RemoveFromRoleAsync(user, "USER");
        }
        else if (status == SubscriptionStatus.Unpaid || status == SubscriptionStatus.Canceled || status == SubscriptionStatus.Paused)
        {
            await _userManager.RemoveFromRoleAsync(user, "PREMIUM_USER");
            await _userManager.AddToRoleAsync(user, "USER");
        }

        _dbContext.SaveChanges();
    }

    private CreateSubscriptionRespModel CreateNewSubscription(User user)
    {
        var service = new Stripe.SubscriptionService();
        string customerId;
        if (user.Subscription != null)
        {
            customerId = user.Subscription.StripeCustomerId;
        }
        else
        {
            customerId = CreateCustomer(user);
        }
        user.Subscription = new Data.Entities.Subscription { StripeCustomerId = customerId };
        var options = new SubscriptionCreateOptions
        {
            Customer = customerId,
            Items = new List<SubscriptionItemOptions> { new() { Price = _configuration.PriceId } },
            PaymentSettings = new() { SaveDefaultPaymentMethod = "on_subscription" },
            PaymentBehavior = "default_incomplete"
        };
        options.AddExpand("latest_invoice.payment_intent");
        options.AddExpand("pending_setup_intent");


        try
        {
            var subscription = service.Create(options);
            CreateSubscriptionRespModel resp;
            if (subscription.PendingSetupIntent != null)
            {
                resp = new CreateSubscriptionRespModel
                {
                    Type = "setup",
                    ClientSecret = subscription.PendingSetupIntent.ClientSecret,
                };
            }
            else
            {
                resp = new CreateSubscriptionRespModel
                {
                    Type = "payment",
                    ClientSecret = subscription.LatestInvoice.PaymentIntent.ClientSecret,
                };
            }
            user.Subscription.StripeSubscriptionId = subscription.Id;
            SubscriptionStatus status = ParseSubscriptionStatus(subscription.Status);
            user.Subscription.Status = status;
            
            return resp;
        }
        catch (StripeException)
        {
            throw new MyBadException("Failed to create subscription.");
        }
    }

    private CreateSubscriptionRespModel SubscribeDuringTrial(User user)
    {
        var service = new Stripe.SubscriptionService();
        var options = new SubscriptionGetOptions
        {
        };
        options.AddExpand("latest_invoice.payment_intent");
        options.AddExpand("pending_setup_intent");
        var subscription = service.Get(user.Subscription.StripeSubscriptionId, options);
        if (subscription != null)
        {
            CreateSubscriptionRespModel resp = new();
            if (subscription.PendingSetupIntent != null)
            {
                resp = new CreateSubscriptionRespModel
                {
                    Type = "setup",
                    ClientSecret = subscription.PendingSetupIntent.ClientSecret,
                };
            }
            user.Subscription.StripeSubscriptionId = subscription.Id;
            SubscriptionStatus status = ParseSubscriptionStatus(subscription.Status);
            user.Subscription.Status = status;
            
            return resp;
        }
        else throw new MyBadException("Failed to load your trialing subscription.");
    }

    private CreateSubscriptionRespModel ResumeAfterTrial(User user)
    {
        var service = new Stripe.SubscriptionService();
        var options = new SubscriptionResumeOptions
        {
            BillingCycleAnchor = SubscriptionBillingCycleAnchor.Now,
        };
        options.AddExpand("latest_invoice.payment_intent");
        options.AddExpand("pending_setup_intent");
        try
        {
            var subscription = service.Resume(user.Subscription.StripeSubscriptionId, options);
            if (subscription != null)
            {
                CreateSubscriptionRespModel resp = new();
                if (subscription.LatestInvoice != null)
                {
                    resp = new CreateSubscriptionRespModel
                    {
                        Type = "payment",
                        ClientSecret = subscription.LatestInvoice.PaymentIntent.ClientSecret,
                    };
                }
                else if (subscription.PendingSetupIntent != null)
                {
                    resp = new CreateSubscriptionRespModel
                    {
                        Type = "setup",
                        ClientSecret = subscription.PendingSetupIntent.ClientSecret,
                    };
                }
                user.Subscription.StripeSubscriptionId = subscription.Id;
                SubscriptionStatus status = ParseSubscriptionStatus(subscription.Status);
                user.Subscription.Status = status;
                
                return resp;
            }
            else throw new MyBadException("Failed to load your trialed subscription.");
        }
        catch (StripeException)
        {
            throw new MyBadException("Failed to resume subscription.");
        }
    }


    private string CreateCustomer(User user)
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

    private SubscriptionStatus ParseSubscriptionStatus(string stripeStatus)
    {
        return stripeStatus.ToLower() switch
        {
            "trialing" => SubscriptionStatus.Trialing,
            "incomplete" => SubscriptionStatus.Incomplete,
            "incomplete_expired" => SubscriptionStatus.IncompleteExpired,
            "active" => SubscriptionStatus.Active,
            "past_due" => SubscriptionStatus.PastDue,
            "canceled" => SubscriptionStatus.Canceled,
            "unpaid" => SubscriptionStatus.Unpaid,
            "paused" => SubscriptionStatus.Paused,
            _ => throw new ArgumentException($"Unknown subscription status: {stripeStatus}")
        };
    }
}
