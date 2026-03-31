using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Certificates;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class CertificateService(
    AppDbContext dbContext,
    ICurrentUserContext currentUserContext,
    CertificateMapper certificateMapper) : ICertificateService
{
    public async Task<CertificateModel> GetCertificateAsync(int certificateId)
    {
        var query = dbContext.Certificates
            .AsNoTracking()
            .Where(c => c.Id == certificateId && c.UserId == currentUserContext.UserId);

        var model = await certificateMapper.ToCertificateModelQueryable(query)
            .FirstOrDefaultAsync();

        if (model is null)
            throw new NotFoundException(ErrorCodes.CertificateNotFound);

        return model;
    }

    public async Task GenerateCertificateAsync(int userCourseId)
    {
        if (await dbContext.Certificates.AnyAsync(c => c.UserCourseId == userCourseId))
            return;

        var userCourse = await dbContext.UserCourses
            .AsNoTracking()
            .Where(uc => uc.Id == userCourseId && uc.UserId == currentUserContext.UserId)
            .Select(uc => new { uc.Id, uc.UserId, uc.CompletedAt })
            .FirstOrDefaultAsync();

        if (userCourse is null)
            throw new NotFoundException(ErrorCodes.EnrollmentNotFound);

        if (!userCourse.CompletedAt.HasValue)
            return;

        dbContext.Certificates.Add(new Certificate
        {
            UserId = userCourse.UserId,
            UserCourseId = userCourse.Id,
            CreatedAt = userCourse.CompletedAt.Value
        });

        await dbContext.SaveChangesAsync();
    }
}

