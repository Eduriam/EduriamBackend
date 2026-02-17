using System.Security.Cryptography;

namespace Eduriam.Application.Services.Implementations;

public static class UserIdentifierService
{
    private const int IdentifierLength = 10;
    private const string AllowedCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public static string GenerateRandomIdentifier()
    {
        return RandomNumberGenerator.GetString(AllowedCharacters, IdentifierLength);
    }
}
