using Eduriam.Application.Models.Certificates;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class CertificateMapper
{
    [MapProperty(nameof(Certificate.Id), nameof(CertificateModel.Id))]
    [MapProperty(nameof(Certificate.User) + "." + nameof(User.Name), nameof(CertificateModel.UserName))]
    [MapProperty(nameof(Certificate.UserProduct) + "." + nameof(UserProduct.Product) + "." + nameof(Product.Name), nameof(CertificateModel.ProductName))]
    [MapProperty(nameof(Certificate.CreatedAt), nameof(CertificateModel.CreatedAt))]
    public partial CertificateModel ToCertificateModel(Certificate certificate);

    public partial IQueryable<CertificateModel> ToCertificateModelQueryable(IQueryable<Certificate> certificates);
}
