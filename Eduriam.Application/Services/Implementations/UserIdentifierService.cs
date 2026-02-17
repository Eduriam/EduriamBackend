using System.Security.Cryptography;

namespace Eduriam.Application.Services.Implementations;

public static class UserIdentifierService
{
    private const int _identifierLength = 10;
    private const string _allowedCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public static string GenerateRandomIdentifier()
    {
        return RandomNumberGenerator.GetString(_allowedCharacters, _identifierLength);
    }
}
