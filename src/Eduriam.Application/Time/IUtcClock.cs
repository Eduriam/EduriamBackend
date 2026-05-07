namespace Eduriam.Application.Time;

public interface IUtcClock
{
    DateTime UtcNow { get; }
}

