namespace Eduriam.Application.Models.Auth;

public class GoogleCallbackModel
{
    public string? Code { get; set; }
    public string? State { get; set; }
    public string? Error { get; set; }
}
