using Matrimony.Branch.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BranchOutboxMessageConfiguration : IEntityTypeConfiguration<BranchOutboxMessage>
{
    public void Configure(EntityTypeBuilder<BranchOutboxMessage> builder)
    {
        builder.ToTable("BranchOutboxMessages");
        builder.Property(message => message.EventType).HasMaxLength(60).IsRequired();
        builder.Property(message => message.LastError).HasMaxLength(500);
        builder.HasIndex(message => new { message.PublishedOn, message.OccurredOn });
    }
}
