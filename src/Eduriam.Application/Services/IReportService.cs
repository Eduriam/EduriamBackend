using Eduriam.Application.Models.Reports;

namespace Eduriam.Application.Services;

public interface IReportService
{
    Task CreateReportAsync(CreateReportModel model);
}

