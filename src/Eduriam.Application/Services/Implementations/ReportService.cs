using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Models.Reports;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class ReportService(AppDbContext dbContext, ICurrentUserContext currentUserContext) : IReportService
{
    public async Task CreateReportAsync(CreateReportModel model)
    {
        if (model.Context?.StudyBlockId is not null)
        {
            var exists = await dbContext.StudyBlocks.AnyAsync(sb => sb.Id == model.Context.StudyBlockId);

            if (!exists)
                throw new NotFoundException(ErrorCodes.StudySessions.StudyBlockNotFound);
        }

        var report = new Report
        {
            UserId = currentUserContext.UserId,
            Type = model.Type,
            ProblemTypeId = model.ProblemTypeId,
            Description = model.Description,
            CreatedAt = DateTime.UtcNow,
        };

        if (model.Context is not null)
        {
            report.Context = new ReportContext
            {
                StudyBlockId = model.Context.StudyBlockId,
                Answer = model.Context.Answer,
            };
        }

        dbContext.Reports.Add(report);
        await dbContext.SaveChangesAsync();
    }
}

