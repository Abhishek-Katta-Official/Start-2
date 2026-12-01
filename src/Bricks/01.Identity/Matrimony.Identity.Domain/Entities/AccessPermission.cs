using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class AccessPermission : AuditableEntity
{
    private AccessPermission()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string ModuleCode { get; private set; } = string.Empty;

    public string Resource { get; private set; } = string.Empty;

    public string Action { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsSystemPermission { get; private set; } = true;

    public bool IsHighPrivilege { get; private set; }

    public bool IsActive { get; private set; } = true;
}
