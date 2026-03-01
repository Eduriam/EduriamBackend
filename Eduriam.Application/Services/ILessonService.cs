using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Models.Lessons;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface ILessonService
{
    Task<int> CreateLessonAsync(CreateLessonModel model);
    Task<IEnumerable<GetLessonBriefModel>> GetLessonsInSectionAsync(int sectionId);
    Task<GetLessonModel> GetLessonAsync(int courseId, int lessonId);
    Task<Lesson?> GetLessonByIdAsync(int lessonId);
    Task UpdateLessonAsync(int lessonId, UpdateLessonModel model);
    Task DeleteLessonAsync(int lessonId);
    Task AddAtomAsync(AtomAddToLessonModel model, int lessonId, int atomId);
}
