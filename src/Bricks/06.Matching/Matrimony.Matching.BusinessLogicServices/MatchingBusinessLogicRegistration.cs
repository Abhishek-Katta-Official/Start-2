using Matrimony.Matching.BusinessLogicServices.Interfaces;
using Matrimony.Matching.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Matching.BusinessLogicServices;

public static class MatchingBusinessLogicRegistration
{
    public static IServiceCollection AddMatchingBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IMatchCandidateService, MatchCandidateService>();
}
