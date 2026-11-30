using Matrimony.Chat.BusinessLogicServices;
using Matrimony.Chat.Infrastructure;
using Matrimony.Chat.Mcp.Tools;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Chat.Mcp;

public static class ChatMcpRegistration
{
    public static IServiceCollection AddChatMcp(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddChatBusinessLogic()
            .AddChatInfrastructure(configuration);

    public static IMcpServerBuilder AddChatTools(this IMcpServerBuilder builder) =>
        builder.WithTools<ChatTools>();
}
