namespace Eduriam.Data.Exceptions;

public class UserNotInCourseException(string? message = null) : Exception(SetMessage(message))
{
    private static string SetMessage(string? message)
        => message ?? "There is no such course registered for this user.";
}
