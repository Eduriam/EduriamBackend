using Microsoft.AspNetCore.Mvc.ApplicationModels;
using System.Text.RegularExpressions;

namespace Eduriam.Api.Conventions;

public partial class KebabCaseControllerModelConvention : IControllerModelConvention
{
    public void Apply(ControllerModel controller)
    {
        var controllerName = controller.ControllerName;
        var kebabCaseName = ConvertToKebabCase(controllerName);
        
        controller.ControllerName = kebabCaseName;
    }

    private static string ConvertToKebabCase(string value)
    {
        if (string.IsNullOrEmpty(value))
            return value;


        return RouteRegex().Replace(value, "-$1").ToLower();
    }

    [GeneratedRegex("(?<!^)([A-Z])")]
    private static partial Regex RouteRegex();
}
