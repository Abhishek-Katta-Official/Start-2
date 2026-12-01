using Matrimony.Identity.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Identity.Infrastructure.Persistence;

public sealed class IdentityDbContext(DbContextOptions<IdentityDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "identity";

    protected override string Schema => SchemaName;

    public DbSet<UserAccount> UserAccounts => Set<UserAccount>();

    public DbSet<OtpChallenge> OtpChallenges => Set<OtpChallenge>();

    public DbSet<UserContact> UserContacts => Set<UserContact>();

    public DbSet<UserCredential> UserCredentials => Set<UserCredential>();

    public DbSet<UserSession> UserSessions => Set<UserSession>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<AccessRole> Roles => Set<AccessRole>();

    public DbSet<AccessPermission> Permissions => Set<AccessPermission>();

    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<UserRoleAssignment> UserRoles => Set<UserRoleAssignment>();

    public DbSet<UserPermissionOverride> UserPermissions => Set<UserPermissionOverride>();

    public DbSet<LoginAttempt> LoginAttempts => Set<LoginAttempt>();

    public DbSet<VerificationChallenge> VerificationChallenges => Set<VerificationChallenge>();

    public DbSet<UserTenantAccess> UserTenantAccess => Set<UserTenantAccess>();
}
