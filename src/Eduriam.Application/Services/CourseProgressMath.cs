namespace Eduriam.Application.Services;

public static class CourseProgressMath
{
    public static int ToProgressPercent(int completed, int total) =>
        total == 0 ? 0 : (int)Math.Clamp(Math.Round(100.0 * completed / total), 0, 100);
}
