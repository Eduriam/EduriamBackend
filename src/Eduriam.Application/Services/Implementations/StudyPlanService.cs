using Eduriam.Application.Models.StudyPlan;
using Eduriam.Data.Data;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class StudyPlanService(AppDbContext dbContext, ICurrentUserContext userContext) : IStudyPlanService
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
                .Select(l => new StudyPlanUpcomingLessonModel { Id = l.Id, Title = l.Name })
                .FirstOrDefaultAsync();

            if (lesson is not null)
                return lesson;
        }

        return null;
    }

    private async Task<StudyPlanUpcomingCourseModel?> GetUpcomingReviewCourseAsync(int userId)
    {
        var today = DateTime.Today;
        return await dbContext.UserCourses
            .AsNoTracking()
            .Where(uc => uc.UserId == userId && uc.StudyMode == CourseStudyMode.Review)
            .OrderBy(uc => uc.CourseId)
            .Where(uc => dbContext.UserAtomProgress.Any(p =>
                p.UserId == userId
                && p.ItemState == LessonItemState.Review
                && p.DateToReview <= today
                && dbContext.LessonAtoms.Any(la =>
                    la.AtomId == p.AtomId && la.Lesson.Section.Chapter.CourseId == uc.CourseId)))
            .Select(uc => new StudyPlanUpcomingCourseModel
            {
                Id = uc.Course.Id,
                Title = uc.Course.Name,
                ThumbnailUrl = uc.Course.ThumbnailUrl
            })
            .FirstOrDefaultAsync();
    }
}
