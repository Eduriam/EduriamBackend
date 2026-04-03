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

        var learnCourseIds = await dbContext.UserCourses
            .AsNoTracking()
            .Where(uc => uc.UserId == userId && uc.StudyMode == CourseStudyMode.Learn)
            .OrderBy(uc => uc.CourseId)
            .Select(uc => uc.CourseId)
            .ToListAsync();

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
        var uc = await dbContext.UserCourses
            .AsNoTracking()
            .Include(x => x.Course)
            .Where(x => x.UserId == userId && x.StudyMode == CourseStudyMode.Review)
            .OrderBy(x => x.CourseId)
            .Where(x => dbContext.UserAtomProgress.Any(p =>
                p.UserId == userId
                && p.ItemState == LessonItemState.Review
                && p.DateToReview <= today
                && dbContext.LessonAtoms.Any(la =>
                    la.AtomId == p.AtomId && la.Lesson.Section.Chapter.CourseId == x.CourseId)))
            .FirstOrDefaultAsync();

        return uc is null
            ? null
            : studyMapper.ToStudyPlanUpcomingCourseModel(uc);
    }
}
