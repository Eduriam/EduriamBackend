using Eduriam.Application.Models.Certificates;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class CertificateMapper
{
    [MapProperty(nameof(Certificate.Id), nameof(CertificateModel.Id), Use = nameof(IntToString))]
    [MapProperty(nameof(Certificate.User) + "." + nameof(User.Name), nameof(CertificateModel.UserName))]
    [MapProperty(nameof(Certificate.UserCourse) + "." + nameof(UserCourse.Course) + "." + nameof(Course.Name), nameof(CertificateModel.CourseName))]
    [MapProperty(nameof(Certificate.CreatedAt), nameof(CertificateModel.CompletedAt), Use = nameof(DateTimeToIsoString))]
    public partial CertificateModel ToCertificateModel(Certificate certificate);

    public partial IQueryable<CertificateModel> ToCertificateModelQueryable(IQueryable<Certificate> certificates);

    private static string IntToString(int id) => id.ToString();
    private static string DateTimeToIsoString(DateTime dt) => dt.ToString("O");
}

