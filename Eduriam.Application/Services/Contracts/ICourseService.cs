using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ICourseService
{
    Task CreateCourse(Course createCourseModel);
    public Task<IEnumerable<GetCourseModel>> GetCourses(CourseFilter filter);
    public Task<IEnumerable<GetCourseModel>> GetUserCourses();
    public Task CreateTopic(int id, CreateTopicModel createTopicModel);
    public Task AddUserWithTopics(AddCourseModel courseModel, int courseId);
    public Task<IEnumerable<TopicRespModel>> GetTopics(int courseId, TopicFilter filter);
    public Task EnableTopicInCourse(int courseId, int topicId);
    public Task DisableTopicInCourse(int courseId, int topicId);
    public Task<CourseWithFeaturedModel> GetWithFeaturedTopics(int courseId);
    Task SelectCourse(int courseId);
}