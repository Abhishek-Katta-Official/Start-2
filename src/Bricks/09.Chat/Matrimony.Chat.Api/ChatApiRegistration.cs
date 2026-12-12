using Matrimony.Endpoints.Controllers;
using Matrimony.Chat.BusinessLogicServices;
using Matrimony.Chat.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Chat.Api;

public static class ChatApiRegistration
{
    public static IServiceCollection AddChatApi(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddChatBusinessLogic()
            .AddChatSchedule()
            .AddChatInfrastructure(configuration)
            .AddBrickControllers(typeof(ChatApiRegistration).Assembly);
}
