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
            .AddScoped<DefaultShortlistProvider>()
            .AddScoped<ShortlistCapacityGuard>()
            .AddScoped<ShortlistAdder>()
            .AddScoped<ShortlistReader>()
            .AddScoped<ShortlistSummaryReader>()
            .AddScoped<ShortlistItemReader>()
            .AddScoped<ShortlistItemAdder>()
            .AddScoped<IShortlistService, ShortlistService>()
            .AddScoped<IMemberShortlistService, MemberShortlistService>()
            .AddScoped<IShortlistItemService, ShortlistItemService>()
            .AddScoped<IShortlistSettingsService, ShortlistSettingsService>();
    }
}
