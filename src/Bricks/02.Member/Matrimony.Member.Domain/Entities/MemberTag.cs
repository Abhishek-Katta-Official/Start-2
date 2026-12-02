using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberTag : AuditableEntity
{
    private MemberTag()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public MemberTagCategory Category { get; private set; }

    public bool IsSystemDefined { get; private set; }

    public bool IsActive { get; private set; }

    public static MemberTag Create(string code, string name, string? description, MemberTagCategory category) => new()
    {
        Code = code.Trim().ToUpperInvariant(),
        Name = name.Trim(),
        Description = description,
        Category = category,
        IsActive = true
    };

    public void Update(string name, string? description, MemberTagCategory category, bool isActive)
    {
        if (IsSystemDefined && !isActive) throw RecordErrors.SystemDefinedProtected();
        (Name, Description, Category, IsActive) = (name.Trim(), description, category, isActive);
    }
}
