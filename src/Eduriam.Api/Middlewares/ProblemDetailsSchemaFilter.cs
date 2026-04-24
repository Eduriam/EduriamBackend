using System.Reflection;
using System.Text.Json.Nodes;
using Eduriam.Application.Errors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eduriam.Api.Middlewares;

public class ProblemDetailsSchemaFilter : ISchemaFilter
{
    private static readonly IReadOnlyList<string> ApplicationErrorCodes = GetApplicationErrorCodes();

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
                var codeSchema = new OpenApiSchema { Type = JsonSchemaType.String, Enum = [] };
                foreach (var code in ApplicationErrorCodes)
                    codeSchema.Enum.Add(JsonValue.Create(code)!);
                concreteSchema.Properties["code"] = codeSchema;
                concreteSchema.Required ??= new HashSet<string>();
                concreteSchema.Required.Add("code");
            }
        }
    }

    private static IReadOnlyList<string> GetApplicationErrorCodes()
    {
        var errorCodes = typeof(ErrorCodes)
            .GetNestedTypes(BindingFlags.Public)
            .SelectMany(type => type.GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy))
            .Where(field => field is { IsLiteral: true, IsInitOnly: false } && field.FieldType == typeof(string))
            .Select(field => field.GetRawConstantValue() as string)
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(value => value, StringComparer.Ordinal)
            .Cast<string>()
            .ToArray();

        return errorCodes;
    }
}
