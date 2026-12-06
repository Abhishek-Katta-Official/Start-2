using Matrimony.Chat.Domain.Repositories;
using Matrimony.Chat.Infrastructure.Persistence;
using Matrimony.Chat.Infrastructure.Repositories;
using Matrimony.DataLayer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Matrimony.Chat.Infrastructure;

public static class ChatInfrastructureRegistration
{
    public static IServiceCollection AddChatInfrastructure(this IServiceCollection services, IConfiguration configuration) =>
        services
            .AddBrickDbContext<ChatDbContext>(configuration, ChatDbContext.SchemaName)
            .AddScoped<IConversationRepository, ConversationRepository>()
            .AddScoped<IChatMessageRepository, ChatMessageRepository>()
            .AddScoped<IChatOutboxRepository, ChatOutboxRepository>()
            .AddScoped<IConversationNumberSequence, ConversationNumberSequence>()
            .AddScoped<IChatUnitOfWork, ChatUnitOfWork>();
}
