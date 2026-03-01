namespace Eduriam.Application.Models.Base;

public class ApiResponse<T>
{
    public T? Data { get; set; }

    public bool Success { get; set; }

    public string? Message { get; set; }

    public object? Meta { get; set; }
}

