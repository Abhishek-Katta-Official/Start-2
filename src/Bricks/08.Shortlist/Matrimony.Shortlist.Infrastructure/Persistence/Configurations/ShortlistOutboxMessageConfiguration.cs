using Matrimony.Shortlist.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Shortlist.Infrastructure.Persistence.Configurations;

public sealed class ShortlistOutboxMessageConfiguration : IEntityTypeConfiguration<ShortlistOutboxMessage>
{
    public void Configure(EntityTypeBuilder<ShortlistOutboxMessage> builder)
    {
        builder.ToTable("ShortlistOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
