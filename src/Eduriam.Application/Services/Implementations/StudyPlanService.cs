using Eduriam.Application.Mappers;
using Eduriam.Application.Models.StudyPlan;
using Eduriam.Data;
using Eduriam.Data.Data;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class StudyPlanService(AppDbContext dbContext, ICurrentUserContext userContext, StudyMapper studyMapper) : IStudyPlanService
{
    public async Task<StudyPlanOverviewModel> GetOverviewAsync()
    {
        var userId = userContext.UserId;
        return new StudyPlanOverviewModel
        {
            UpcomingLearnLesson = await GetUpcomingLearnLessonAsync(userId),
            UpcomingReviewCourse = await GetUpcomingReviewCourseAsync(userId)
        };
    }

    private async Task<StudyPlanUpcomingLessonModel?> GetUpcomingLearnLessonAsync(int userId)
    {
        var directLearnCourseIdsQuery = dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.Product.Type == ProductType.Course && up.StudyMode == CourseStudyMode.Learn)
            .Select(up => up.ProductId);

        var pathLearnCourseIdsQuery = dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.Product.Type == ProductType.StudyPath && up.StudyMode == CourseStudyMode.Learn)
            .Join(
                dbContext.StudyPathProducts.AsNoTracking(),
                up => up.ProductId,
                spc => spc.ParentProductId,
                (_, spc) => spc.ProductId);

        var learnCourseIdsQuery = directLearnCourseIdsQuery.Union(pathLearnCourseIdsQuery);

        var upcomingLessonId = await dbContext.Lessons
            .AsNoTracking()
            .Where(l =>
                learnCourseIdsQuery.Contains(l.Section.Chapter.CourseId)
                && !dbContext.UserLessons.Any(ul => ul.UserId == userId && ul.IsCompleted && ul.LessonId == l.Id))
            .OrderBy(l => l.Section.Chapter.CourseId)
            .OrderByCourseStructure()
            .Select(l => (int?)l.Id)
            .FirstOrDefaultAsync();

        if (upcomingLessonId is null)
            return null;

        var upcomingLesson = await dbContext.Lessons
            .AsNoTracking()
            .Include(l => l.Section)
            .ThenInclude(s => s.Chapter)
            .ThenInclude(c => c.Product)
            .FirstOrDefaultAsync(l => l.Id == upcomingLessonId.Value);

        return upcomingLesson is null
            || upcomingLesson.Section?.Chapter?.Product is null
            ? null
            : studyMapper.ToStudyPlanUpcomingLessonModel(upcomingLesson);
    }

    private async Task<StudyPlanUpcomingCourseModel?> GetUpcomingReviewCourseAsync(int userId)
    {
        var today = DateTimeUtc.Today;
        var uc = await dbContext.UserProducts
            .AsNoTracking()
            .Include(x => x.Product)
            .Where(x => x.UserId == userId && x.Product.Type == ProductType.Course && x.StudyMode == CourseStudyMode.Review)
            .OrderBy(x => x.ProductId)
            .Where(x => dbContext.UserAtomProgress.Any(p =>
                p.UserId == userId
                && p.ItemState == LessonItemState.Review
                && p.DateToReview <= today
                && dbContext.LessonAtoms.Any(la =>
                    la.AtomId == p.AtomId && la.Lesson.Section.Chapter.CourseId == x.ProductId)))
            .FirstOrDefaultAsync();

        return uc is null
            ? null
            : studyMapper.ToStudyPlanUpcomingCourseModel(uc);
    }
}
