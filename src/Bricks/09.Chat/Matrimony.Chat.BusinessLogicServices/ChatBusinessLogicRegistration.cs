using Matrimony.Chat.BusinessLogicServices.Interfaces;
using Matrimony.Chat.BusinessLogicServices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Chat.BusinessLogicServices;

public static class ChatBusinessLogicRegistration
{
    public static IServiceCollection AddChatBusinessLogic(this IServiceCollection services) =>
        services.AddScoped<IChatMessageService, ChatMessageService>();
}
