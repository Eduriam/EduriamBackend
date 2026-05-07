using Eduriam.Api.Middlewares;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eduriam.Api.Filters;

public sealed class GlobalErrorResponsesOperationFilter : IOperationFilter
{
    private static readonly (string StatusCode, string Description)[] ErrorResponses =
    [
        ("400", "Bad Request"),
        ("401", "Unauthorized"),
        ("403", "Forbidden"),
        ("404", "Not Found"),
        ("500", "Internal Server Error")
    ];

    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Responses is null)
            operation.Responses = new OpenApiResponses();

        foreach (var (statusCode, description) in ErrorResponses)
        {
            if (!operation.Responses.TryGetValue(statusCode, out var response) || response is null)
            {
                response = new OpenApiResponse { Description = description };
                operation.Responses[statusCode] = response;
            }

            if (string.IsNullOrWhiteSpace(response.Description))
                response.Description = description;

            if (response is OpenApiResponse concreteResponse && concreteResponse.Content is null)
                concreteResponse.Content = new Dictionary<string, OpenApiMediaType>();

            if (response.Content is null)
                continue;

            if (!response.Content.ContainsKey("application/json"))
            {
                var errorSchema = context.SchemaGenerator.GenerateSchema(typeof(ApplicationProblemDetails), context.SchemaRepository);
                response.Content["application/json"] = new OpenApiMediaType { Schema = errorSchema };
            }
        }
    }
}
