using Eduriam.Data.Entities;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.AspNetCore.Identity;

namespace Eduriam.Data.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        UserManager<User> UserManager { get; set; }
        IUserRepository UserRepository { get; set; }
        ICourseRepository CourseRepository { get; set; }
        ITopicRepository TopicRepository { get; set; }
        ILessonItemRepository LessonItemRepository { get; set; }
        ILessonRepository LessonRepository { get; set; }
        IExerciseRepository ExerciseRepository { get; set; }
        ILearningStepRepository LearningStepRepository { get; set; }

        public void SaveChanges();
    }
}
