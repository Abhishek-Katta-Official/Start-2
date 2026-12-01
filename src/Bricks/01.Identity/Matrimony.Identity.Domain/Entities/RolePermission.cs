using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class RolePermission : AuditableEntity
{
    private RolePermission()
    {
    }

    public Guid RoleId { get; private set; }

    public Guid PermissionId { get; private set; }

    public DateTimeOffset AssignedOn { get; private set; }

    public Guid? AssignedByUserId { get; private set; }

    public static RolePermission Grant(Guid roleId, Guid permissionId, Guid? assignedByUserId, DateTimeOffset now) =>
        new() { RoleId = roleId, PermissionId = permissionId, AssignedByUserId = assignedByUserId, AssignedOn = now };
}
