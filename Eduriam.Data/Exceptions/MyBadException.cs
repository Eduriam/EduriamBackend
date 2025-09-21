namespace Eduriam.Data.Exceptions;

public class MyBadException(string? message) : Exception(SetMessage(message))
{
    private static string SetMessage(string? message)
        => message ?? "Oops, something went wrong.";
}
