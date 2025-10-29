namespace Eduriam.Application.Services.Implementations;

static internal class SM2
{
    public static double ComputeEF(double oldEF, int responseQuality)
    {
        var newEF = oldEF + (0.1 - (5.0 - responseQuality) * (0.08 + (5.0 - responseQuality) * 0.02));
        return newEF >= 1.3 ? newEF : 1.3;
    }
}
