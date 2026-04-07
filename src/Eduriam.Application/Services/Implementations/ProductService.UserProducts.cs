using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public partial class ProductService
{
    public async Task<IReadOnlyList<CourseCatalogProductModelBase>> GetMyProductsAsync()
    {
        var userId = currentUserContext.UserId;

        var enrolledCourseProductIds = await dbContext.UserCourses
            .AsNoTracking()
            .Where(uc => uc.UserId == userId)
            .Select(uc => uc.Course.ProductId)
            .Distinct()
            .ToListAsync();

        var pathProductIds = await dbContext.StudyPaths
            .AsNoTracking()
            .Where(p => p.StudyPathCourses.Any(spc => enrolledCourseProductIds.Contains(spc.Course.ProductId)))
            .Select(p => p.ProductId)
            .Distinct()
            .ToListAsync();

        var productIds = enrolledCourseProductIds
            .Concat(pathProductIds)
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        var models = new List<CourseCatalogProductModelBase>(productIds.Count);
        foreach (var productId in productIds)
            models.Add(await GetByIdAsync(productId));

        return models;
    }

    public async Task EnrollMeInProductAsync(int productId)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException(ErrorCodes.ProductNotFound);

        if (product.Type == ProductType.Course)
        {
            var courseId = await dbContext.Courses
                .AsNoTracking()
                .Where(c => c.ProductId == productId)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (courseId == 0)
                throw new NotFoundException(ErrorCodes.CourseNotFound);

            await EnrollMeInCourseAsync(courseId);
            return;
        }

        var memberCourseIds = await dbContext.StudyPathCourses
            .AsNoTracking()
            .Where(spc => spc.StudyPath.ProductId == productId)
            .Select(spc => spc.CourseId)
            .Distinct()
            .ToListAsync();

        if (memberCourseIds.Count == 0)
            throw new NotFoundException(ErrorCodes.StudyPathNotFound);

        var userId = currentUserContext.UserId;
        var alreadyEnrolled = await dbContext.UserCourses
            .AsNoTracking()
            .Where(uc => uc.UserId == userId && memberCourseIds.Contains(uc.CourseId))
            .Select(uc => uc.CourseId)
            .ToHashSetAsync();

        foreach (var courseId in memberCourseIds)
        {
            if (alreadyEnrolled.Contains(courseId))
                continue;

            dbContext.UserCourses.Add(new UserCourse
            {
                UserId = userId,
                CourseId = courseId,
                StudyMode = CourseStudyMode.Learn
            });
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task UnenrollMeFromProductAsync(int productId)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException(ErrorCodes.ProductNotFound);

        if (product.Type == ProductType.Course)
        {
            var courseId = await dbContext.Courses
                .AsNoTracking()
                .Where(c => c.ProductId == productId)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (courseId == 0)
                return;

            await UnenrollMeFromCourseAsync(courseId);
            return;
        }

        var memberCourseIds = await dbContext.StudyPathCourses
            .AsNoTracking()
            .Where(spc => spc.StudyPath.ProductId == productId)
            .Select(spc => spc.CourseId)
            .Distinct()
            .ToListAsync();

        if (memberCourseIds.Count == 0)
            return;

        var userId = currentUserContext.UserId;
        var rows = await dbContext.UserCourses
            .Where(uc => uc.UserId == userId && memberCourseIds.Contains(uc.CourseId))
            .ToListAsync();

        if (rows.Count == 0)
            return;

        dbContext.UserCourses.RemoveRange(rows);
        await dbContext.SaveChangesAsync();
    }

    public async Task ChangeMyProductAsync(int productId, ChangeUserCoursePatchModel patch)
    {
        var product = await dbContext.Products
            .AsNoTracking()
            .Select(p => new { p.Id, p.Type })
            .FirstOrDefaultAsync(p => p.Id == productId)
            ?? throw new NotFoundException(ErrorCodes.ProductNotFound);

        if (product.Type == ProductType.Course)
        {
            var courseId = await dbContext.Courses
                .AsNoTracking()
                .Where(c => c.ProductId == productId)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (courseId == 0)
                throw new NotFoundException(ErrorCodes.CourseNotFound);

            await ChangeMyCourseAsync(courseId, patch);
            return;
        }

        var memberCourseIds = await dbContext.StudyPathCourses
            .AsNoTracking()
            .Where(spc => spc.StudyPath.ProductId == productId)
            .Select(spc => spc.CourseId)
            .Distinct()
            .ToListAsync();

        if (memberCourseIds.Count == 0)
            throw new NotFoundException(ErrorCodes.StudyPathNotFound);

        var userId = currentUserContext.UserId;
        var enrolledRows = await dbContext.UserCourses
            .Where(uc => uc.UserId == userId && memberCourseIds.Contains(uc.CourseId))
            .ToListAsync();

        if (enrolledRows.Count == 0)
            throw new NotFoundException(ErrorCodes.EnrollmentNotFound);

        if (!patch.StudyMode.HasValue)
            return;

        var mode = patch.StudyMode.Value
            ?? throw new HandledException(ErrorCodes.ValidationFailed);

        foreach (var row in enrolledRows)
            row.StudyMode = mode;

        await dbContext.SaveChangesAsync();
    }

    private async Task EnrollMeInCourseAsync(int courseId)
    {
        var userId = currentUserContext.UserId;

        if (!await dbContext.Courses.AnyAsync(c => c.Id == courseId))
            throw new NotFoundException(ErrorCodes.CourseNotFound);

        if (await dbContext.UserCourses.AnyAsync(uc => uc.UserId == userId && uc.CourseId == courseId))
            return;

        dbContext.UserCourses.Add(new UserCourse
        {
            UserId = userId,
            CourseId = courseId,
            StudyMode = CourseStudyMode.Learn
        });
        await dbContext.SaveChangesAsync();
    }

    private async Task UnenrollMeFromCourseAsync(int courseId)
    {
        var userId = currentUserContext.UserId;

        var userCourse = await dbContext.UserCourses
            .FirstOrDefaultAsync(uc => uc.UserId == userId && uc.CourseId == courseId);

        if (userCourse is null)
            return;

        dbContext.UserCourses.Remove(userCourse);
        await dbContext.SaveChangesAsync();
    }

    private async Task ChangeMyCourseAsync(int courseId, ChangeUserCoursePatchModel patch)
    {
        var userId = currentUserContext.UserId;

        var userCourse = await dbContext.UserCourses
            .FirstOrDefaultAsync(uc => uc.UserId == userId && uc.CourseId == courseId)
                ?? throw new NotFoundException(ErrorCodes.EnrollmentNotFound);

        if (!patch.StudyMode.HasValue)
            return;

        var mode = patch.StudyMode.Value
            ?? throw new HandledException(ErrorCodes.ValidationFailed);

        userCourse.StudyMode = mode;
        await dbContext.SaveChangesAsync();
    }
}

