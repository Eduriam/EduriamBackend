namespace Eduriam.Application.Services;
public static class UserIdentifierService
{
    private const int _identifierLength = 10;
    private const string _allowedCharacters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public static string GenerateRandomIdentifier()
    {
        var stringChars = new char[_identifierLength];

        for (var i = 0; i < stringChars.Length; i++)
        {
            stringChars[i] = _allowedCharacters[Random.Shared.Next(_allowedCharacters.Length)];
        }

        return new string(stringChars);
    }
}
