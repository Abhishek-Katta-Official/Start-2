using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Matrimony.Verification.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Persistence;

public sealed class VerificationDbContext(DbContextOptions<VerificationDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "verification";

    public const string CaseNumberSequence = "CaseNumbers";

    protected override string Schema => SchemaName;

    public DbSet<VerificationCase> VerificationCases => Set<VerificationCase>();

    public DbSet<VerificationEvidence> VerificationEvidence => Set<VerificationEvidence>();

    public DbSet<VerificationReview> VerificationReviews => Set<VerificationReview>();

    public DbSet<VerificationResult> VerificationResults => Set<VerificationResult>();

    public DbSet<VerificationAppeal> VerificationAppeals => Set<VerificationAppeal>();

    public DbSet<VerificationAuditEntry> VerificationAuditEntries => Set<VerificationAuditEntry>();

    public DbSet<VerificationOutboxMessage> VerificationOutboxMessages => Set<VerificationOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasSequence<long>(CaseNumberSequence, SchemaName).StartsAt(1).IncrementsBy(1);
    }
}
