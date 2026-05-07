namespace Eduriam.Application.Services.Implementations;

/// <summary>
/// Implements the SM-2 spaced repetition algorithm for computing easiness factors.
/// See: https://en.wikipedia.org/wiki/SuperMemo#Description_of_SM-2_algorithm
/// </summary>
internal static class SM2
{
    private const double MinEasinessFactor = 1.3;
    private const double MaxResponseQuality = 5.0;
    private const double BaseAdjustment = 0.1;
    private const double LinearCoefficient = 0.08;
    private const double QuadraticCoefficient = 0.02;

    public static double ComputeEasinessFactor(double previousEasiness, int responseQuality)
    {
        double qualityDelta = MaxResponseQuality - responseQuality;
        double adjustment = BaseAdjustment - qualityDelta * (LinearCoefficient + qualityDelta * QuadraticCoefficient);
        double newEasiness = previousEasiness + adjustment;

        return Math.Max(newEasiness, MinEasinessFactor);
    }
}
