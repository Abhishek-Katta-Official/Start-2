using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace Matrimony.Api.Composition;

public static class ControllerConventions
{
    public static void Apply(MvcOptions options)
    {
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        options.OutputFormatters.RemoveType<HttpNoContentOutputFormatter>();
    }
}
