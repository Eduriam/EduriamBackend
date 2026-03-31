using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface ILessonService
{
    Task<int> CreateLessonAsync(LessonCreateModel model);
    Task<PagedResult<LessonModel>> GetLessonsAsync(LessonFilter filter);
    Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId);
    Task<LessonModel?> GetLessonByIdAsync(int lessonId);
    Task UpdateLessonAsync(int lessonId, LessonUpdateModel model);
    Task DeleteLessonAsync(int lessonId);
    Task AddAtomAsync(AtomAddToLessonModel model, int lessonId, int atomId);
}
