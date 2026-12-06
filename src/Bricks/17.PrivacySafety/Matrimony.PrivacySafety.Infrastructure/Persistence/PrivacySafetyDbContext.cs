using Matrimony.DataLayer;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Persistence;

public sealed class PrivacySafetyDbContext(DbContextOptions<PrivacySafetyDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "privacy";

    protected override string Schema => SchemaName;

    public DbSet<MemberBlock> MemberBlocks => Set<MemberBlock>();

    public DbSet<ConsentPurpose> ConsentPurposes => Set<ConsentPurpose>();

    public DbSet<ConsentText> ConsentTexts => Set<ConsentText>();

    public DbSet<ConsentRecord> ConsentRecords => Set<ConsentRecord>();

    public DbSet<PrivacyPreference> PrivacyPreferences => Set<PrivacyPreference>();

    public DbSet<SafetyReport> SafetyReports => Set<SafetyReport>();

    public DbSet<ModerationCase> ModerationCases => Set<ModerationCase>();

    public DbSet<SafetyRestriction> SafetyRestrictions => Set<SafetyRestriction>();

    public DbSet<DataSubjectRequest> DataSubjectRequests => Set<DataSubjectRequest>();

    public DbSet<PrivacyAuditEntry> PrivacyAuditEntries => Set<PrivacyAuditEntry>();

    public DbSet<PrivacySafetyOutboxMessage> PrivacySafetyOutboxMessages => Set<PrivacySafetyOutboxMessage>();
}
