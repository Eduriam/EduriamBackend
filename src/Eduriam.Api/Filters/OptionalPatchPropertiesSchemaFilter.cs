using System.Reflection;
using System.Text.Json;
using Eduriam.Application.Models.Common;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eduriam.Api.Filters;

/// <summary>
/// Swashbuckle marks non-nullable reference types as <c>required</c>. <see cref="Optional{T}"/> is a struct, so
/// <c>Optional&lt;string?&gt;</c> properties are treated as required even though PATCH payloads may omit them.
/// This filter removes <c>required</c> for properties whose CLR type is <see cref="Optional{T}"/>.
/// </summary>
public sealed class OptionalPatchPropertiesSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is not OpenApiSchema concreteSchema)
            return;

        if (concreteSchema.Properties is null || concreteSchema.Properties.Count == 0)
            return;

        if (concreteSchema.Required is null || concreteSchema.Required.Count == 0)
            return;

        var type = context.Type;
        if (type is null)
            return;

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var propType = prop.PropertyType;
            if (!propType.IsGenericType || propType.GetGenericTypeDefinition() != typeof(Optional<>))
                continue;

            var key = FindSchemaPropertyKey(prop, concreteSchema.Properties);
            if (key is not null)
                concreteSchema.Required.Remove(key);
        }
    }

    private static string? FindSchemaPropertyKey(PropertyInfo prop, IDictionary<string, IOpenApiSchema> properties)
    {
        var camel = JsonNamingPolicy.CamelCase.ConvertName(prop.Name);
        foreach (var key in properties.Keys)
        {
            if (string.Equals(key, prop.Name, StringComparison.Ordinal)
                || string.Equals(key, camel, StringComparison.Ordinal))
                return key;
        }

        return null;
    }
}
