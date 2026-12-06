using Matrimony.Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Chat.Infrastructure.Persistence.Configurations;

public sealed class ChatReportReferenceConfiguration : IEntityTypeConfiguration<ChatReportReference>
{
    public void Configure(EntityTypeBuilder<ChatReportReference> builder)
    {
        builder.ToTable("ChatReportReferences");
        builder.HasIndex(reference => reference.ConversationId);
        builder.HasIndex(reference => reference.SafetyReportId);
    }
}
