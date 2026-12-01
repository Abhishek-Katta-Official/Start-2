using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class UserRoleAssignment : AuditableEntity
{
    private UserRoleAssignment()
    {
    }

    public Guid UserId { get; private set; }

    public Guid RoleId { get; private set; }

    public RoleScope ScopeType { get; private set; }

    public Guid? TenantId { get; private set; }

    public Guid? BranchId { get; private set; }

    public Guid? AssignedByUserId { get; private set; }

    public DateTimeOffset AssignedOn { get; private set; }

    public DateTimeOffset? ExpiresOn { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static UserRoleAssignment Assign(Guid userId, AccessRole role, AccessScope scope, Guid? assignedByUserId, DateTimeOffset now, DateTimeOffset? expiresOn)
    {
        role.EnsureAssignable();
        var valid = (scope.Type == RoleScope.User ? scope : scope with { Type = role.ScopeType }).EnsureValid();
        return new()
        {
            UserId = userId,
            RoleId = role.Id,
            ScopeType = valid.Type,
            TenantId = valid.TenantId,
            BranchId = valid.BranchId,
            AssignedByUserId = assignedByUserId,
            AssignedOn = now,
            ExpiresOn = expiresOn
        };
    }

    public bool IsEffective(DateTimeOffset now) => IsActive && (ExpiresOn is null || ExpiresOn > now);

    public void Revoke() => IsActive = false;
}
