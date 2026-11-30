using Matrimony.Matchmaker.BusinessLogicServices.Interfaces;
using Matrimony.Matchmaker.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matchmaker.BusinessLogicServices;

public static class MatchmakerBusinessLogicRegistration
{
    public static IServiceCollection AddMatchmakerBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IMatchmakerStaffService, MatchmakerStaffService>();
}
