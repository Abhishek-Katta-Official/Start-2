using Matrimony.Shortlist.BusinessLogicServices;
using Matrimony.Shortlist.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Shortlist.Api;

public static class ShortlistApiRegistration
{
    public static IServiceCollection AddShortlistApi(this IServiceCollection services) =>
        services
            .AddShortlistBusinessLogic()
            .AddShortlistInfrastructure();
}
