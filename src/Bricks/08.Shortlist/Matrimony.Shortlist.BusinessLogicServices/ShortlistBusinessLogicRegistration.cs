using Matrimony.Shortlist.BusinessLogicServices.Helpers;
using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Matrimony.Shortlist.BusinessLogicServices;

public static class ShortlistBusinessLogicRegistration
{
    public static IServiceCollection AddShortlistBusinessLogic(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        return services
            .AddScoped<ShortlistAdder>()
            .AddScoped<ShortlistReader>()
            .AddScoped<IShortlistService, ShortlistService>()
            .AddScoped<IShortlistSettingsService, ShortlistSettingsService>();
    }
}
