using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Topics;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface ICourseService
{
    void CreateCourse(Course createCourseModel);
    public Task<IEnumerable<GetCourseModel>> GetCourses(CourseFilter filter);
    public Task<IEnumerable<GetCourseModel>> GetUserCourses();
    public Task CreateTopic(long id, CreateTopicModel createTopicModel);
    public Task AddUserWithTopics(AddCourseModel courseModel, long courseId);
    public Task<IEnumerable<TopicRespModel>> GetTopics(long courseId, TopicFilter filter);
    public Task EnableTopicInCourse(long courseId, long topicId);
    public Task DisableTopicInCourse(long courseId, long topicId);
    public Task<CourseWithFeaturedModel> GetWithFeaturedTopics(long courseId);
    Task SelectCourse(long courseId);
}