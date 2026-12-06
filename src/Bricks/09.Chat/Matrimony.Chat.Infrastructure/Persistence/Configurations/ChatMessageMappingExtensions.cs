using Matrimony.Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Chat.Infrastructure.Persistence.Configurations;

public static class ChatMessageMappingExtensions
{
    public static EntityTypeBuilder<ChatMessage> MapMessageIndexes(this EntityTypeBuilder<ChatMessage> builder)
    {
        builder.HasIndex(message => new { message.ConversationId, message.SenderUserId, message.ClientMessageId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(message => new { message.ConversationId, message.Sequence }).IsUnique().HasFilter("[IsDeleted] = 0");
        return builder;
    }
}
