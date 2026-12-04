using Matrimony.Interest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestOutboxMessageConfiguration : IEntityTypeConfiguration<InterestOutboxMessage>
{
    public void Configure(EntityTypeBuilder<InterestOutboxMessage> builder)
    {
        builder.ToTable("InterestOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
