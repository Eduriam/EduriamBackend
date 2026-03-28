namespace Eduriam.Application.Exceptions;

public class InternalServerErrorException(string? message = null)
    : Exception(message ?? "An unexpected error occurred.")
{
}
