using Eduriam.Application.DTO.Courses;
using Eduriam.Application.DTO.Topics;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts
{
    public interface ICourseService
    {
        void CreateCourse(Course createCourseDTO);
        public Task<IEnumerable<GetCourseDTO>> GetCourses(CourseFilter filter);
        public Task<IEnumerable<GetCourseDTO>> GetUserCourses();
        public Task CreateTopic(long id, CreateTopicDTO createTopicDTO);
        public Task AddUserWithTopics(AddCourseDTO courseDTO, long courseId);
        public Task<IEnumerable<TopicRespDTO>> GetTopics(long courseId, TopicFilter filter);
        public Task EnableTopicInCourse(long courseId, long topicId);
        public Task DisableTopicInCourse(long courseId, long topicId);
        public Task<CourseWithFeaturedDTO> GetWithFeaturedTopics(long courseId);
        Task SelectCourse(long courseId);
    }
}