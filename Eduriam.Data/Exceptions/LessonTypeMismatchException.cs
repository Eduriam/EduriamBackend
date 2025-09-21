namespace Eduriam.Data.Exceptions;

public class LessonTypeMismatchException (string? message = null) : Exception(SetMessage(message))
{

    private static string SetMessage(string? message)
        => message ?? "The lesson item has a different type than the lesson.";
}
