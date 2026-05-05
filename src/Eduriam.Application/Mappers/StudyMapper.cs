using Eduriam.Application.Models.StudyBlocks;
using Eduriam.Application.Models.StudyPlan;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class StudyMapper
{
    public StudyPlanUpcomingLessonModel ToStudyPlanUpcomingLessonModel(Lesson lesson)
    {
        var chapter = lesson.Section.Chapter;
        var product = chapter.Product;
        return new StudyPlanUpcomingLessonModel
        {
            Id = lesson.Id,
            Title = lesson.Name,
            ThumbnailUrl = lesson.ThumbnailUrl,
            Course = new StudyPlanUpcomingLessonModel.CourseModel { Id = product.Id, LogoId = product.LogoId, Name = product.Name },
            Chapter = new StudyPlanUpcomingLessonModel.ChapterModel { Id = chapter.Id, Order = chapter.Order },
        };
    }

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
