using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eduriam.Api.Middlewares;

public class ProblemDetailsSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if ((context.Type == typeof(ProblemDetails) || context.Type.IsSubclassOf(typeof(ProblemDetails)))
                && schema is OpenApiSchema concreteSchema)
        {
            // This prevents Swagger from adding the dummy "additionalProp" keys
            concreteSchema.AdditionalProperties = null;
            concreteSchema.AdditionalPropertiesAllowed = false;
        }
    }
}
