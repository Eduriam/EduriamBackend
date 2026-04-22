using System.Globalization;
using System.Text;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace Eduriam.Application.Services.Implementations;

internal sealed class UsernameGeneratorService(UserManager<User> userManager) : IUsernameGeneratorService
{
    private const int MaxAttempts = 20;

    public async Task<string> GenerateUniqueUsernameAsync(string displayNameSource, CancellationToken cancellationToken = default)
    {
        var basePart = BuildHandleBase(displayNameSource);
        var maxBaseLength = User.UserNameMaxLength - UserIdentifierService.GenerateRandomIdentifier().Length;
        if (basePart.Length > maxBaseLength)
            basePart = basePart[..maxBaseLength];

        if (basePart.Length == 0)
            basePart = "user";

        for (var attempt = 0; attempt < MaxAttempts; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var candidate = $"{basePart}{UserIdentifierService.GenerateRandomIdentifier()}";
            if (candidate.Length > User.UserNameMaxLength)
                candidate = candidate[..User.UserNameMaxLength];

            if (await userManager.FindByNameAsync(candidate) is null)
                return candidate;
        }

        throw new HandledException(ErrorCodes.Auth.FailedToGenerateUniqueUsername);
    }

    private static string BuildHandleBase(string name)
    {
        var stripped = StripDiacriticsLettersAndDigits(name);
        var sb = new StringBuilder(stripped.Length);
        const string allowed = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        foreach (var c in stripped)
        {
            if (allowed.Contains(c))
                sb.Append(c);
        }

        return sb.ToString();
    }

    private static string StripDiacriticsLettersAndDigits(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        var normalized = name.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (var c in normalized)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                sb.Append(c);
        }

        return sb.ToString();
    }
}
