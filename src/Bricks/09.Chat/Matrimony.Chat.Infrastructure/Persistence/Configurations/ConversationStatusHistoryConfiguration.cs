using Matrimony.DataLayer.Conventions;
using Matrimony.Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Chat.Infrastructure.Persistence.Configurations;

public sealed class ConversationStatusHistoryConfiguration : IEntityTypeConfiguration<ConversationStatusHistory>
{
    public void Configure(EntityTypeBuilder<ConversationStatusHistory> builder)
    {
        builder.ToTable("ConversationStatusHistory");
        builder.Property(history => history.FromStatus).StoreAsString(20);
        builder.Property(history => history.ToStatus).StoreAsRequiredString(20);
        builder.Property(history => history.Reason).HasMaxLength(200).IsRequired();
        builder.HasIndex(history => new { history.ConversationId, history.ChangedOn });
    }
}
