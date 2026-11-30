using Matrimony.Verification.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Persistence;

public sealed class VerificationDbContext(DbContextOptions<VerificationDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "verification";

    protected override string Schema => SchemaName;

    public DbSet<VerificationRequest> VerificationRequests => Set<VerificationRequest>();
}
