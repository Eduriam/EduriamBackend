using Eduriam.Data.Entities;

namespace Eduriam.Data.Repositories.Contracts;

public interface ILessonItemRepository : IRepositoryBase<Atom>
{
    Task<IEnumerable<Atom>> GetNewInLessonOrderedAsync(int lessonId);
    Task<IEnumerable<Atom>> GetOverdueToReviewInCourseOrderedAsync(int courseId);
    Task<IEnumerable<Atom>> GetToReviewInLessonOrderedAsync(int lessonId);
    Task<UserAtomProgress> GetUserLessonItemAsync(int itemId);
}