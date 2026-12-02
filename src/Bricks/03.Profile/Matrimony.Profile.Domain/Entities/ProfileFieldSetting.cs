using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Profile.Domain.Entities;

public sealed class ProfileFieldSetting : AuditableEntity
{
    private ProfileFieldSetting()
    {
    }

    public ConfigurationScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public string FieldCode { get; private set; } = string.Empty;

    public string? Label { get; private set; }

    public string? HelpText { get; private set; }

    public string? Placeholder { get; private set; }

    public int? DisplayOrder { get; private set; }

    public bool? Visible { get; private set; }

    public bool? Editable { get; private set; }

    public bool? Required { get; private set; }

    public bool? PubliclyVisible { get; private set; }

    public bool? Searchable { get; private set; }

    public decimal? MinValue { get; private set; }

    public decimal? MaxValue { get; private set; }

    public int? MinLength { get; private set; }

    public int? MaxLength { get; private set; }

    public string? Pattern { get; private set; }

    public static ProfileFieldSetting Create(ConfigurationScope scope, Guid? scopeId, string fieldCode) =>
        new() { Scope = scope, ScopeId = scope == ConfigurationScope.Platform ? null : scopeId, FieldCode = fieldCode };

    public void Change(ProfileFieldOverride value) =>
        (Label, HelpText, Placeholder, DisplayOrder, Visible, Editable, Required, PubliclyVisible, Searchable, MinValue, MaxValue, MinLength, MaxLength, Pattern) =
        (value.Label, value.HelpText, value.Placeholder, value.DisplayOrder, value.Visible, value.Editable, value.Required, value.PubliclyVisible, value.Searchable, value.MinValue, value.MaxValue, value.MinLength, value.MaxLength, value.Pattern);

    public ProfileFieldOverride ToOverride() =>
        new(FieldCode, Label, HelpText, Placeholder, DisplayOrder, Visible, Editable, Required, PubliclyVisible, Searchable, MinValue, MaxValue, MinLength, MaxLength, Pattern);
}
