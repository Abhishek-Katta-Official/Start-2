using Matrimony.PrivacySafety.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence.Configurations;

public sealed class PrivacySafetyOutboxMessageConfiguration : IEntityTypeConfiguration<PrivacySafetyOutboxMessage>
{
    public void Configure(EntityTypeBuilder<PrivacySafetyOutboxMessage> builder)
    {
        builder.ToTable("PrivacySafetyOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.Code).HasMaxLength(60);
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
