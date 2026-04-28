using Eduriam.Application.Time;

namespace Eduriam.Application.Tests.TestHelpers;

public sealed class TestUtcClock(DateTime utcNow) : IUtcClock
{
    public DateTime UtcNow { get; } = utcNow;
}

