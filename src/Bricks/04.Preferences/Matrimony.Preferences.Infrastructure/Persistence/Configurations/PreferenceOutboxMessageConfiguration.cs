using Matrimony.Preferences.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Preferences.Infrastructure.Persistence.Configurations;

public sealed class PreferenceOutboxMessageConfiguration : IEntityTypeConfiguration<PreferenceOutboxMessage>
{
    public void Configure(EntityTypeBuilder<PreferenceOutboxMessage> builder)
    {
        builder.ToTable("PreferenceOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
