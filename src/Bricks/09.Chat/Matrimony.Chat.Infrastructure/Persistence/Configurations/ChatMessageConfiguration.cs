using Matrimony.DataLayer.Conventions;
using Matrimony.Chat.Domain.Entities;
using Matrimony.Chat.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Chat.Infrastructure.Persistence.Configurations;

public sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("ChatMessages");
        builder.Property(message => message.ClientMessageId).HasMaxLength(ChatMessageRules.MaximumClientMessageIdLength).IsRequired();
        builder.Property(message => message.Text).HasMaxLength(ChatMessageRules.MaximumTextLength);
        builder.Property(message => message.MessageType).StoreAsRequiredString(20);
        builder.Property(message => message.Status).StoreAsRequiredString(20);
        builder.MapMessageIndexes();
    }
}
