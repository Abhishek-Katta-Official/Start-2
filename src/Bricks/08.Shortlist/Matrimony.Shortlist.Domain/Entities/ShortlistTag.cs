using Matrimony.SharedKernel;
using Matrimony.Shortlist.Domain.Rules;

namespace Matrimony.Shortlist.Domain.Entities;

public sealed class ShortlistTag : AuditableEntity
{
    private ShortlistTag()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string? Color { get; private set; }

    public bool IsSystemDefined { get; private set; }

    public static ShortlistTag Create(Guid ownerUserId, string name, string? color) =>
        new() { OwnerUserId = ownerUserId, Name = ShortlistTagRules.NormalizeName(name), Color = ShortlistTagRules.NormalizeColor(color) };

    public static ShortlistTag CreateSystemDefined(Guid ownerUserId, string name) =>
        new() { OwnerUserId = ownerUserId, Name = name, IsSystemDefined = true };

    public void Rename(string name, string? color)
    {
        ShortlistTagRules.EnsureEditable(this);
        Name = ShortlistTagRules.NormalizeName(name);
        Color = ShortlistTagRules.NormalizeColor(color);
    }
}
