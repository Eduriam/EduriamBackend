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
    [MapProperty(nameof(Lesson.Section) + "." + nameof(Section.Chapter) + "." + nameof(Chapter.Product) + "." + nameof(Product.Id), nameof(StudyPlanUpcomingLessonModel.Course) + "." + nameof(StudyPlanUpcomingLessonModel.CourseModel.Id))]
    [MapProperty(nameof(Lesson.Section) + "." + nameof(Section.Chapter) + "." + nameof(Chapter.Product) + "." + nameof(Product.LogoId), nameof(StudyPlanUpcomingLessonModel.Course) + "." + nameof(StudyPlanUpcomingLessonModel.CourseModel.LogoId))]
    [MapProperty(nameof(Lesson.Section) + "." + nameof(Section.Chapter) + "." + nameof(Chapter.Product) + "." + nameof(Product.Name), nameof(StudyPlanUpcomingLessonModel.Course) + "." + nameof(StudyPlanUpcomingLessonModel.CourseModel.Name))]
    [MapProperty(nameof(Lesson.Section) + "." + nameof(Section.Chapter) + "." + nameof(Chapter.Id), nameof(StudyPlanUpcomingLessonModel.Chapter) + "." + nameof(StudyPlanUpcomingLessonModel.ChapterModel.Id))]
    [MapProperty(nameof(Lesson.Section) + "." + nameof(Section.Chapter) + "." + nameof(Chapter.Order), nameof(StudyPlanUpcomingLessonModel.Chapter) + "." + nameof(StudyPlanUpcomingLessonModel.ChapterModel.Order))]
    public partial StudyPlanUpcomingLessonModel ToStudyPlanUpcomingLessonModel(Lesson lesson);

    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.Id), nameof(StudyPlanUpcomingCourseModel.Id))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.Name), nameof(StudyPlanUpcomingCourseModel.Name))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.LogoId), nameof(StudyPlanUpcomingCourseModel.LogoId))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.ThumbnailUrl), nameof(StudyPlanUpcomingCourseModel.ThumbnailUrl))]
    public partial StudyPlanUpcomingCourseModel ToStudyPlanUpcomingCourseModel(UserProduct userProduct);

    public partial StudyBlockModel ToStudyBlockModel(StudyBlock block);
    public partial IQueryable<StudyBlockModel> ToStudyBlockModelQueryable(IQueryable<StudyBlock> blocks);

    public partial StudySessionBlockModel ToStudySessionBlockModel(StudyBlock block);
    public partial IQueryable<StudySessionBlockModel> ToStudySessionBlockModelQueryable(IQueryable<StudyBlock> blocks);
    public partial IEnumerable<StudySessionBlockModel> ToStudySessionBlockModels(IEnumerable<StudyBlock> blocks);
}
