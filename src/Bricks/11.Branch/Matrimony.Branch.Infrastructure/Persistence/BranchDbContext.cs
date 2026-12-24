using Matrimony.Branch.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Branch.Infrastructure.Persistence;

public sealed class BranchDbContext(DbContextOptions<BranchDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "tenant";

    protected override string Schema => SchemaName;

    public DbSet<BureauBranch> BureauBranches => Set<BureauBranch>();

    public DbSet<BranchOpeningPeriod> BranchOpeningPeriods => Set<BranchOpeningPeriod>();

    public DbSet<BranchClosedDate> BranchClosedDates => Set<BranchClosedDate>();

    public DbSet<BranchHistoryEntry> BranchHistoryEntries => Set<BranchHistoryEntry>();

    public DbSet<BranchTransfer> BranchTransfers => Set<BranchTransfer>();

    public DbSet<BranchOutboxMessage> BranchOutboxMessages => Set<BranchOutboxMessage>();
}
