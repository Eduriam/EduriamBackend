using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Collections.Generic;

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

            if (context.Type == typeof(ApplicationProblemDetails))
            {
                concreteSchema.Properties ??= new Dictionary<string, IOpenApiSchema>();
                concreteSchema.Properties.TryAdd("code", new OpenApiSchema { Type = Microsoft.OpenApi.JsonSchemaType.String });
                concreteSchema.Required ??= new HashSet<string>();
                concreteSchema.Required.Add("code");
            }
        }
    }
}
