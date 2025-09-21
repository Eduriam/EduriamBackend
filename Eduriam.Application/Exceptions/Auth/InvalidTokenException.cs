namespace Eduriam.Application.Exceptions.Auth;

public class InvalidTokenException(string? message) : Exception(message)
{
}
