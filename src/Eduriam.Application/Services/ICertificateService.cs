using Eduriam.Application.Models.Certificates;

namespace Eduriam.Application.Services;

public interface ICertificateService
{
    Task<CertificateModel> GetCertificateAsync(int certificateId);
    Task GenerateCertificateAsync(int userProductId);
}

