using Matrimony.Endpoints.Controllers;
using Matrimony.Member.BusinessLogicServices;
using Matrimony.Member.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Member.Api;

public static class MemberApiRegistration
{
    public static IServiceCollection AddMemberApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddMemberBusinessLogic()
            .AddMemberOutboxDispatch()
            .AddMemberInfrastructure(configuration)
            .AddBrickControllers(typeof(MemberApiRegistration).Assembly);
}
