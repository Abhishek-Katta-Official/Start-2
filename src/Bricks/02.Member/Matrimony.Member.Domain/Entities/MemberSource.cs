using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberSource : AuditableEntity
{
    private MemberSource()
    {
    }

    public string Code { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public bool IsSystemDefined { get; private set; }

    public bool IsActive { get; private set; }

    public int DisplayOrder { get; private set; }

    public static MemberSource Create(string code, string name, string? description, int displayOrder) => new()
    {
        Code = code.Trim().ToUpperInvariant(),
        Name = name.Trim(),
        Description = description,
        IsActive = true,
        DisplayOrder = Math.Max(0, displayOrder)
    };

    public void Update(string name, string? description, int displayOrder, bool isActive)
    {
        if (IsSystemDefined && !isActive) throw RecordErrors.SystemDefinedProtected();
        (Name, Description, DisplayOrder, IsActive) = (name.Trim(), description, Math.Max(0, displayOrder), isActive);
    }
}
