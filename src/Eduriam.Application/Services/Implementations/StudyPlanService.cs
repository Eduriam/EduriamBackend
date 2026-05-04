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
        var completedLessonIds = await dbContext.UserLessons
            .AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.IsCompleted)
            .Select(ul => ul.LessonId)
            .ToListAsync();

        var directLearnCourseIds = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.UserId == userId && up.Product.Type == ProductType.Course && up.StudyMode == CourseStudyMode.Learn)
            .OrderBy(up => up.ProductId)
            .Select(up => up.ProductId)
            .ToListAsync();

        var pathLearnCourseIds = await (
            from up in dbContext.UserProducts.AsNoTracking()
            join spc in dbContext.StudyPathProducts.AsNoTracking() on up.ProductId equals spc.ParentProductId
            where up.UserId == userId && up.Product.Type == ProductType.StudyPath && up.StudyMode == CourseStudyMode.Learn
            orderby spc.ProductId
            select spc.ProductId).Distinct().ToListAsync();

        var learnCourseIds = directLearnCourseIds
            .Concat(pathLearnCourseIds)
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        var lessons = await dbContext.Lessons
            .AsNoTracking()
            .Include(l => l.Section)
            .ThenInclude(s => s.Chapter)
            .ThenInclude(c => c.Product)
            .Where(l => learnCourseIds.Contains(l.Section.Chapter.CourseId) && !completedLessonIds.Contains(l.Id))
            .OrderByCourseStructure()
            .ToListAsync();

        var firstLessonByCourseId = lessons
            .GroupBy(l => l.Section.Chapter.CourseId)
            .ToDictionary(g => g.Key, g => g.First());

        var upcomingLesson = learnCourseIds
            .Select(courseId => firstLessonByCourseId.GetValueOrDefault(courseId))
            .FirstOrDefault(lesson => lesson is not null);

        if (upcomingLesson is not null)
            return studyMapper.ToStudyPlanUpcomingLessonModel(upcomingLesson);

        return null;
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
