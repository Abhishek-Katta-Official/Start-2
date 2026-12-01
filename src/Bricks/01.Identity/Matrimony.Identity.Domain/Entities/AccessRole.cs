using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Identity.Domain.Entities;

public sealed class AccessRole : AuditableEntity
{
    private AccessRole()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public RoleScope ScopeType { get; private set; }

    public bool IsSystemRole { get; private set; }

    public bool IsActive { get; private set; } = true;

    public static AccessRole Create(string code, string name, string? description, RoleScope scope) => new()
    {
        Code = RoleRules.NormalizeCode(code),
        Name = RoleRules.RequireName(name),
        Description = description?.Trim(),
        ScopeType = scope
    };

    public void Update(string name, string? description, bool isActive)
    {
        Name = RoleRules.RequireName(name);
        Description = description?.Trim();
        IsActive = isActive;
    }

    public void EnsureAssignable()
    {
        if (!IsActive)
        {
            throw new BusinessRuleException("identity.role_inactive", $"The role {Name} is inactive and can't be assigned.");
        }
    }
}
