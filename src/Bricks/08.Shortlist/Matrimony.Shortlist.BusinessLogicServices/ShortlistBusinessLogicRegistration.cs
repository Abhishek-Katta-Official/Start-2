using Matrimony.Shortlist.BusinessLogicServices.Interfaces;
using Matrimony.Shortlist.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.BusinessLogicServices;

public static class ShortlistBusinessLogicRegistration
{
    public static IServiceCollection AddShortlistBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IShortlistEntryService, ShortlistEntryService>();
}
