namespace Eduriam.Data.Exceptions;

public class SubscriptionErrorException : Exception
{
    public SubscriptionErrorException(string? message) : base(message) { }
}
