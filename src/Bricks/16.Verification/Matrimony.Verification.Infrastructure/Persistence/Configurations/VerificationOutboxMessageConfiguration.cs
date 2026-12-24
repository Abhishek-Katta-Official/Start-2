using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Verification.Infrastructure.Persistence.Configurations;

public sealed class VerificationOutboxMessageConfiguration : IEntityTypeConfiguration<VerificationOutboxMessage>
{
    public void Configure(EntityTypeBuilder<VerificationOutboxMessage> builder)
    {
        builder.ToTable("VerificationOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.TypeCode).HasMaxLength(40).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
