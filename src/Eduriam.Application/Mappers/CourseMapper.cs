using Eduriam.Application.Models.Courses;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class CourseMapper
{
    [MapperIgnoreTarget(nameof(GetCourseModel.IsEnrolled))]
    [MapperIgnoreTarget(nameof(GetCourseModel.Prerequisites))]
    public partial GetCourseModel ToGetCourseModel(Course course);
    public partial IEnumerable<GetCourseModel> ToGetCourseModels(IEnumerable<Course> courses);
    public partial IQueryable<GetCourseModel> ToGetCourseModelQueryable(IQueryable<Course> courses);
}
