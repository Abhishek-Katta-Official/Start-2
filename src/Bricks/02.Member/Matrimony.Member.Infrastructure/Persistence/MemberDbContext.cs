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
}
