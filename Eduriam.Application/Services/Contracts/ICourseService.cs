using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ICourseService
{
    Task CreateCourseAsync(Course createCourseModel);
    Task<IEnumerable<GetCourseModel>> GetCoursesAsync(CourseFilter filter);
    Task<IEnumerable<GetCourseModel>> GetUserCoursesAsync();
    Task CreateTopicAsync(int id, CreateTopicModel createTopicModel);
    Task AddUserWithTopicsAsync(AddCourseModel courseModel, int courseId);
    Task<IEnumerable<TopicRespModel>> GetTopicsAsync(int courseId, TopicFilter filter);
    Task EnableTopicInCourseAsync(int courseId, int topicId);
    Task DisableTopicInCourseAsync(int courseId, int topicId);
    Task<CourseWithFeaturedModel> GetWithFeaturedTopicsAsync(int courseId);
    Task SelectCourseAsync(int courseId);
}