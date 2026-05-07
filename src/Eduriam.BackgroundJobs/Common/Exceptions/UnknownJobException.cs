namespace Eduriam.BackgroundJobs.Common.Exceptions;

internal sealed class UnknownJobException(string job) : Exception($"Unknown job '{job}'.")
{
    public string Job { get; } = job;
}
