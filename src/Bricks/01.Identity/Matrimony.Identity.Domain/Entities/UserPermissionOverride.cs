using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserPermissionOverride : AuditableEntity
{
    private UserPermissionOverride()
    {
    }

    public Guid UserId { get; private set; }

    public Guid PermissionId { get; private set; }

    public PermissionEffect Effect { get; private set; }

    public RoleScope ScopeType { get; private set; }

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public string Reason { get; private set; } = string.Empty;

    public Guid AssignedByUserId { get; private set; }

    public DateTimeOffset AssignedOn { get; private set; }

    public DateTimeOffset? ExpiresOn { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static UserPermissionOverride Grant(Guid userId, Guid permissionId, PermissionEffect effect, AccessScope scope, string? reason, Guid assignedByUserId, DateTimeOffset now, DateTimeOffset? expiresOn)
    {
        var valid = scope.EnsureValid();
        return new()
        {
            UserId = userId,
            PermissionId = permissionId,
            Effect = effect,
            ScopeType = valid.Type,
            TenantId = valid.TenantId,
            BranchId = valid.BranchId,
            Reason = reason.TrimToNull() ?? throw new BusinessRuleException("identity.reason_required", "Give a business reason for this permission override."),
            AssignedByUserId = assignedByUserId,
            AssignedOn = now,
            ExpiresOn = expiresOn
        };
    }

    public bool IsEffective(DateTimeOffset now) => IsActive && (ExpiresOn is null || ExpiresOn > now);

    public void Revoke() => IsActive = false;
}
