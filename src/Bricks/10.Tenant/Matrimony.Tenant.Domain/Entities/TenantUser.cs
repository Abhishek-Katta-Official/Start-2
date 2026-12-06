using Matrimony.SharedKernel;
using Matrimony.Tenant.Domain.Enums;

namespace Matrimony.Tenant.Domain.Entities;

public sealed class TenantUser : AuditableEntity, ITenantScoped
{
    private TenantUser()
    {
    }

    public Guid TenantId { get; private set; }

    public Guid UserId { get; private set; }

    public TenantUserStatus Status { get; private set; }

    public string RoleAssignmentReference { get; private set; } = string.Empty;

    public DateTimeOffset? JoinedOn { get; private set; }

    public DateTimeOffset? LastAccessOn { get; private set; }

    public bool IsCurrent => Status is TenantUserStatus.Invited or TenantUserStatus.Active;

    public static TenantUser Join(Guid tenantId, Guid userId, string roleAssignmentReference, DateTimeOffset now) => new()
    {
        TenantId = tenantId,
        UserId = userId,
        Status = TenantUserStatus.Active,
        RoleAssignmentReference = roleAssignmentReference,
        JoinedOn = now
    };
}
