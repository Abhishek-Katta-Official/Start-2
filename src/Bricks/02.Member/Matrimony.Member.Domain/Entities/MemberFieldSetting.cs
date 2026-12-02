using Matrimony.Member.Domain.Enums;
using Matrimony.SharedKernel;

namespace Matrimony.Member.Domain.Entities;

public sealed class MemberFieldSetting : AuditableEntity
{
    private MemberFieldSetting()
    {
    }

    public ConfigurationScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public string PropertyName { get; private set; } = string.Empty;

    public string? Label { get; private set; }

    public string? HelpText { get; private set; }

    public string? Placeholder { get; private set; }

    public int? DisplayOrder { get; private set; }

    public bool? Visible { get; private set; }

    public bool? Editable { get; private set; }

    public bool? Required { get; private set; }

    public static MemberFieldSetting Create(ConfigurationScope scope, Guid? scopeId, string propertyName) =>
        new() { Scope = scope, ScopeId = scope == ConfigurationScope.Platform ? null : scopeId, PropertyName = propertyName };

    public void Change(string? label, string? helpText, string? placeholder, int? displayOrder, bool? visible, bool? editable, bool? required) =>
        (Label, HelpText, Placeholder, DisplayOrder, Visible, Editable, Required) = (label, helpText, placeholder, displayOrder, visible, editable, required);
}
