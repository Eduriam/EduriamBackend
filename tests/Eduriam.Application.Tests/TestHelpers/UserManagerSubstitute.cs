using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Eduriam.Application.Tests.TestHelpers;

internal static class UserManagerSubstitute
{
    public static UserManager<User> Create()
    {
        var store = Substitute.For<IUserStore<User>>();

        var options = Microsoft.Extensions.Options.Options.Create(new IdentityOptions());
        var passwordHasher = Substitute.For<IPasswordHasher<User>>();
        var userValidators = Array.Empty<IUserValidator<User>>();
        var passwordValidators = Array.Empty<IPasswordValidator<User>>();
        var normalizer = Substitute.For<ILookupNormalizer>();
        var errors = new IdentityErrorDescriber();
        var services = Substitute.For<IServiceProvider>();
        var logger = Substitute.For<ILogger<UserManager<User>>>();

        return Substitute.For<UserManager<User>>(store, options, passwordHasher, userValidators, passwordValidators,
            normalizer, errors, services, logger);
    }
}

