using Matrimony.Branch.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BranchHistoryEntryConfiguration : IEntityTypeConfiguration<BranchHistoryEntry>
{
    public void Configure(EntityTypeBuilder<BranchHistoryEntry> builder)
    {
        builder.ToTable("BranchHistoryEntries");
        builder.Property(entry => entry.Action).HasMaxLength(40).IsRequired();
        builder.Property(entry => entry.Reason).HasMaxLength(500);
        builder.HasIndex(entry => new { entry.BranchId, entry.OccurredOn });
    }
}
