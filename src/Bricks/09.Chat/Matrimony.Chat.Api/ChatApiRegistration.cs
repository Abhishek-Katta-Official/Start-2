using Matrimony.Chat.BusinessLogicServices;
using Matrimony.Chat.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Chat.Api;

public static class ChatApiRegistration
{
    public static IServiceCollection AddChatApi(this IServiceCollection services) =>
        services
            .AddChatBusinessLogic()
            .AddChatInfrastructure();
}
