using Eduriam.Application.Mappers;
using Eduriam.Application.Models.StudyPlan;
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
            .Where(up => up.UserId == userId && up.CourseId.HasValue && up.StudyMode == CourseStudyMode.Learn)
            .OrderBy(up => up.CourseId)
            .Select(up => up.CourseId!.Value)
            .ToListAsync();

        var pathLearnCourseIds = await (
            from up in dbContext.UserProducts.AsNoTracking()
            join spc in dbContext.StudyPathCourses.AsNoTracking() on up.StudyPathId equals spc.StudyPathId
            where up.UserId == userId && up.StudyPathId.HasValue && up.StudyMode == CourseStudyMode.Learn
            orderby spc.CourseId
            select spc.CourseId).Distinct().ToListAsync();

        var learnCourseIds = directLearnCourseIds
            .Concat(pathLearnCourseIds)
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        foreach (var courseId in learnCourseIds)
        {
            var lesson = await dbContext.Lessons
                .AsNoTracking()
                .Where(l => l.Section.Chapter.CourseId == courseId && !completedLessonIds.Contains(l.Id))
                .OrderByCourseStructure()
                .FirstOrDefaultAsync();

            if (lesson is not null)
                return studyMapper.ToStudyPlanUpcomingLessonModel(lesson);
        }

        return null;
    }

    private async Task<StudyPlanUpcomingCourseModel?> GetUpcomingReviewCourseAsync(int userId)
    {
        var today = DateTime.Today;
        var uc = await dbContext.UserProducts
            .AsNoTracking()
            .Include(x => x.Course)
            .ThenInclude(c => c!.Product)
            .Where(x => x.UserId == userId && x.CourseId.HasValue && x.StudyMode == CourseStudyMode.Review)
            .OrderBy(x => x.CourseId)
            .Where(x => dbContext.UserAtomProgress.Any(p =>
                p.UserId == userId
                && p.ItemState == LessonItemState.Review
                && p.DateToReview <= today
                && dbContext.LessonAtoms.Any(la =>
                    la.AtomId == p.AtomId && la.Lesson.Section.Chapter.CourseId == x.CourseId!.Value)))
            .FirstOrDefaultAsync();

        return uc is null
            ? null
            : studyMapper.ToStudyPlanUpcomingCourseModel(uc);
    }
}
