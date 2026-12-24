using Matrimony.Matchmaker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerOutboxMessageConfiguration : IEntityTypeConfiguration<MatchmakerOutboxMessage>
{
    public void Configure(EntityTypeBuilder<MatchmakerOutboxMessage> builder)
    {
        builder.ToTable("MatchmakerOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
