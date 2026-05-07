namespace Eduriam.Application.Models.Certificates;

public class CertificateModel
{
    public int Id { get; set; } = default!;
    public string UserName { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = default!;
}

