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
            throw new NotFoundException(ErrorCodes.Courses.CertificateNotFound);

        return model;
    }

    public async Task GenerateCertificateAsync(int userProductId)
    {
        if (await dbContext.Certificates.AnyAsync(c => c.UserProductId == userProductId))
            return;

        var userProduct = await dbContext.UserProducts
            .AsNoTracking()
            .Where(up => up.Id == userProductId && up.UserId == currentUserContext.UserId)
            .Select(up => new { up.Id, up.UserId, up.CompletedAt })
            .FirstOrDefaultAsync();

        if (userProduct is null)
            throw new NotFoundException(ErrorCodes.Courses.EnrollmentNotFound);

        if (!userProduct.CompletedAt.HasValue)
            return;

        dbContext.Certificates.Add(new Certificate
        {
            UserId = userProduct.UserId,
            UserProductId = userProduct.Id,
            CreatedAt = userProduct.CompletedAt.Value
        });

        await dbContext.SaveChangesAsync();
    }
}

