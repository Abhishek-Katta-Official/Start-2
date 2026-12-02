using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Persistence;

public sealed class MemberDbContext(DbContextOptions<MemberDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "member";

    protected override string Schema => SchemaName;

    public DbSet<MemberAccount> MemberAccounts => Set<MemberAccount>();

    public DbSet<MemberNumberSequence> MemberNumberSequences => Set<MemberNumberSequence>();

    public DbSet<MemberUser> MemberUsers => Set<MemberUser>();

    public DbSet<MemberTenant> MemberTenants => Set<MemberTenant>();

    public DbSet<MemberBranchHistory> MemberBranchHistory => Set<MemberBranchHistory>();

    public DbSet<MemberStatusHistory> MemberStatusHistory => Set<MemberStatusHistory>();

    public DbSet<MemberRegistration> MemberRegistrations => Set<MemberRegistration>();

    public DbSet<MemberSource> MemberSources => Set<MemberSource>();

    public DbSet<MemberRelationship> MemberRelationships => Set<MemberRelationship>();

    public DbSet<MemberAccessGrant> MemberAccessGrants => Set<MemberAccessGrant>();

    public DbSet<MemberConsent> MemberConsents => Set<MemberConsent>();

    public DbSet<MemberTag> MemberTags => Set<MemberTag>();

    public DbSet<MemberTagAssignment> MemberTagAssignments => Set<MemberTagAssignment>();

    public DbSet<MemberMergeHistory> MemberMergeHistory => Set<MemberMergeHistory>();

    public DbSet<MemberDeletionRequest> MemberDeletionRequests => Set<MemberDeletionRequest>();

    public DbSet<MemberOutboxMessage> MemberOutboxMessages => Set<MemberOutboxMessage>();

    public DbSet<MemberFieldSetting> MemberFieldSettings => Set<MemberFieldSetting>();
}
