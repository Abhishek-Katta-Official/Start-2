using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserTenantAccess : AuditableEntity
{
    private UserTenantAccess()
    {
    }

    public Guid UserId { get; private set; }

    public Guid TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public RoleScope AccessType { get; private set; }

    public TenantAccessStatus Status { get; private set; }

    public bool IsDefault { get; private set; }

    public Guid? GrantedByUserId { get; private set; }

    public DateTimeOffset GrantedOn { get; private set; }

    public DateTimeOffset? ExpiresOn { get; private set; }

    public static UserTenantAccess Grant(Guid userId, Guid tenantId, Guid? branchId, bool isDefault, Guid? grantedByUserId, DateTimeOffset now, DateTimeOffset? expiresOn) => new()
    {
        UserId = userId,
        TenantId = tenantId,
        BranchId = branchId,
        AccessType = branchId is null ? RoleScope.Tenant : RoleScope.Branch,
        Status = TenantAccessStatus.Active,
        IsDefault = isDefault,
        GrantedByUserId = grantedByUserId,
        GrantedOn = now,
        ExpiresOn = expiresOn
    };

    public bool IsEffective(DateTimeOffset now) => Status == TenantAccessStatus.Active && (ExpiresOn is null || ExpiresOn > now);

    public void Revoke() => Status = TenantAccessStatus.Revoked;

    public void MakeDefault(bool isDefault) => IsDefault = isDefault;
}
