namespace Eduriam.Data.Exceptions;

public class AccessDeniedException(string message) : Exception(SetMessage(message))
{
    private static string SetMessage(string? message)
        => message ?? "You are not authorized to do this.";
}
