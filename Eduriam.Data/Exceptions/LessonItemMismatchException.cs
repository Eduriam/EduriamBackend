namespace Eduriam.Data.Exceptions;

public class LessonItemMismatchException(string? message) : Exception(SetMessage(message))
{
    private static string SetMessage(string? message)
        => message ?? "The learning step and the exercise belong to different lesson item.";
}
