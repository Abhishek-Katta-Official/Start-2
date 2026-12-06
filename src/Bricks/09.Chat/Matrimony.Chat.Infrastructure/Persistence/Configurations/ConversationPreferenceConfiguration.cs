using Matrimony.Chat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Chat.Infrastructure.Persistence.Configurations;

public sealed class ConversationPreferenceConfiguration : IEntityTypeConfiguration<ConversationPreference>
{
    public void Configure(EntityTypeBuilder<ConversationPreference> builder)
    {
        builder.ToTable("ConversationPreferences");
        builder.HasIndex(preference => new { preference.ConversationId, preference.MemberUserId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(preference => preference.MemberUserId);
    }
}
