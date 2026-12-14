using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Cadeira.App.Configurations;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class DevelopmentOnlyAttribute : Attribute;

internal sealed class DevelopmentRoutes : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        foreach (var controller in application.Controllers)
        {
            foreach (var action in controller.Actions.Where(x => x.Attributes.OfType<DevelopmentOnlyAttribute>().Any()).ToArray())
                controller.Actions.Remove(action);
        }
    }
}
