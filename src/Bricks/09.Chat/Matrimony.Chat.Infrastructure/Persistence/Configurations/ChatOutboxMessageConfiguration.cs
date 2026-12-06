using Matrimony.Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Chat.Infrastructure.Persistence.Configurations;

public sealed class ChatOutboxMessageConfiguration : IEntityTypeConfiguration<ChatOutboxMessage>
{
    public void Configure(EntityTypeBuilder<ChatOutboxMessage> builder)
    {
        builder.ToTable("ChatOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
