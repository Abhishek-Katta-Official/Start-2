using Matrimony.Branch.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence.Configurations;

public sealed class BranchTransferConfiguration : IEntityTypeConfiguration<BranchTransfer>
{
    private const string UnfinishedFilter = "[IsDeleted] = 0 AND [Status] IN ('Requested', 'Accepted')";

    public void Configure(EntityTypeBuilder<BranchTransfer> builder)
    {
        builder.ToTable("BranchTransfers");
        builder.Property(transfer => transfer.Status).StoreAsRequiredString();
        builder.Property(transfer => transfer.Reason).HasMaxLength(500).IsRequired();
        builder.Property(transfer => transfer.DecisionNote).HasMaxLength(500);
        builder.Ignore(transfer => transfer.IsOpen);
        ConfigureIndexes(builder);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<BranchTransfer> builder)
    {
        builder.HasIndex(transfer => transfer.MemberUserId).IsUnique().HasFilter(UnfinishedFilter).HasDatabaseName("IX_BranchTransfers_UnfinishedMember");
        builder.HasIndex(transfer => new { transfer.MemberUserId, transfer.RequestedOn });
        builder.HasIndex(transfer => new { transfer.TenantId, transfer.RequestedOn });
        builder.HasIndex(transfer => new { transfer.FromBranchId, transfer.Status });
        builder.HasIndex(transfer => new { transfer.ToBranchId, transfer.Status });
        builder.HasIndex(transfer => new { transfer.Status, transfer.ExpiresOn });
    }
}
