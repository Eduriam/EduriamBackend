namespace Eduriam.Application.Services;

public interface ICourseProgressComputation
{
    Task<Dictionary<int, int>> GetLessonCountsByCourseAsync(List<int> courseIds);
    Task<Dictionary<int, int>> GetCompletedLessonCountsByUserAndCoursesAsync(int userId, List<int> courseIds);
    Task<Dictionary<int, int>> GetLessonCountsByChapterAsync(List<int> chapterIds);
    Task<Dictionary<int, int>> GetCompletedLessonCountsByUserAndChaptersAsync(int userId, List<int> chapterIds);
}
