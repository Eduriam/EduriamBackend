using Eduriam.Application.Models.Common;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Eduriam.Api.Filters;

public sealed class OptionalSchemaFilter : ISchemaFilter
{
    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        var type = context.Type;
        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(Optional<>))
            return;

        if (schema is not OpenApiSchema target)
            return;

        OpenApiSchema? effectiveInner = null;
        if (target.Properties is not null
            && target.Properties.TryGetValue("value", out var valueSchema)
            && valueSchema is OpenApiSchema concreteValue)
        {
            effectiveInner = concreteValue;
        }
        else
        {
            var innerType = type.GetGenericArguments()[0];
            var generatedInner = context.SchemaGenerator.GenerateSchema(innerType, context.SchemaRepository);
            effectiveInner = generatedInner as OpenApiSchema;
        }

        if (effectiveInner is null)
            return;

        target.Properties?.Clear();
        target.Required?.Clear();
        target.Enum?.Clear();
        target.AllOf?.Clear();
        target.AnyOf?.Clear();
        target.OneOf?.Clear();

        target.Type = effectiveInner.Type;
        target.Format = effectiveInner.Format;
        target.Description = effectiveInner.Description;
        target.Deprecated = effectiveInner.Deprecated;

        target.Enum = effectiveInner.Enum;
        target.Items = effectiveInner.Items;
        target.Properties = effectiveInner.Properties;
        target.Required = effectiveInner.Required;
        target.AdditionalProperties = effectiveInner.AdditionalProperties;
        target.AdditionalPropertiesAllowed = effectiveInner.AdditionalPropertiesAllowed;

        target.AllOf = effectiveInner.AllOf;
        target.AnyOf = effectiveInner.AnyOf;
        target.OneOf = effectiveInner.OneOf;
    }
}

