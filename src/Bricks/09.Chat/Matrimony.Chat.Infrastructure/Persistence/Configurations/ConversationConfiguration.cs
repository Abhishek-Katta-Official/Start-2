using Matrimony.DataLayer.Conventions;
using Matrimony.Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Chat.Infrastructure.Persistence.Configurations;

public sealed class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations");
        builder.Property(conversation => conversation.ConversationNumber).HasMaxLength(30).IsRequired();
        builder.Property(conversation => conversation.Status).StoreAsRequiredString(20);
        builder.Property(conversation => conversation.StatusReason).HasMaxLength(60);
        builder.Property(conversation => conversation.LastMessagePreview).HasMaxLength(100);
        builder.HasIndex(conversation => new { conversation.MemberAUserId, conversation.MemberBUserId }).IsUnique().HasFilter("[IsDeleted] = 0 AND [Status] <> 'Closed'");
    }
}
