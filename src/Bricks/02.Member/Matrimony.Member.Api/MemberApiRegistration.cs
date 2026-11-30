using Matrimony.Member.BusinessLogicServices;
using Matrimony.Member.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.Api;

public static class MemberApiRegistration
{
    public static IServiceCollection AddMemberApi(this IServiceCollection services) =>
        services
            .AddMemberBusinessLogic()
            .AddMemberInfrastructure();
}
