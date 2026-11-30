using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.BusinessLogicServices;

public static class MemberBusinessLogicRegistration
{
    public static IServiceCollection AddMemberBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IMemberAccountService, MemberAccountService>();
}
