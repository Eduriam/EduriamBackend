using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Application.Models.StudyPlan;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class StudyMapper
{
    [MapProperty(nameof(Lesson.Name), nameof(StudyPlanUpcomingLessonModel.Title))]
    public partial StudyPlanUpcomingLessonModel ToStudyPlanUpcomingLessonModel(Lesson lesson);

    [MapProperty(nameof(UserProduct.Course) + "." + nameof(Course.Id), nameof(StudyPlanUpcomingCourseModel.Id))]
    [MapProperty(nameof(UserProduct.Course) + "." + nameof(Course.Product) + "." + nameof(Product.Name), nameof(StudyPlanUpcomingCourseModel.Title))]
    [MapProperty(nameof(UserProduct.Course) + "." + nameof(Course.Product) + "." + nameof(Product.ThumbnailUrl), nameof(StudyPlanUpcomingCourseModel.ThumbnailUrl))]
    public partial StudyPlanUpcomingCourseModel ToStudyPlanUpcomingCourseModel(UserProduct userProduct);

    public partial StudyBlockModel ToStudyBlockModel(StudyBlock block);
    public partial IQueryable<StudyBlockModel> ToStudyBlockModelQueryable(IQueryable<StudyBlock> blocks);

    public partial StudySessionBlockModel ToStudySessionBlockModel(StudyBlock block);
    public partial IQueryable<StudySessionBlockModel> ToStudySessionBlockModelQueryable(IQueryable<StudyBlock> blocks);
    public partial IEnumerable<StudySessionBlockModel> ToStudySessionBlockModels(IEnumerable<StudyBlock> blocks);
}
