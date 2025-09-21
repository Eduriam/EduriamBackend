namespace Eduriam.Data.Exceptions;

public class CourseMismatchException(string message) : Exception(SetMessage(message))
{
    private static string SetMessage(string? message)
        => message ?? "The topic and lesson belong to different course.";
}
