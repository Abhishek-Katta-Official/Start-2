using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Chat.Infrastructure;

public static class ChatInfrastructureRegistration
{
    public static IServiceCollection AddChatInfrastructure(this IServiceCollection services) =>
        services.AddSingleton<IChatMessageRepository, InMemoryChatMessageRepository>();
}
