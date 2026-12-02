using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PreferenceFieldSetting : AuditableEntity
{
    private PreferenceFieldSetting()
    {
    }

    public PreferenceConfigurationScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public string FieldCode { get; private set; } = string.Empty;

    public string? Label { get; private set; }

    public string? HelpText { get; private set; }

    public string? Placeholder { get; private set; }

    public int? DisplayOrder { get; private set; }

    public bool? Visible { get; private set; }

    public bool? Enabled { get; private set; }

    public bool? Required { get; private set; }

    public bool? Searchable { get; private set; }

    public bool? Scorable { get; private set; }

    public List<PreferenceMatchMode> Modes { get; private set; } = [];

    public List<PreferenceOperator> Operators { get; private set; } = [];

    public PreferenceMatchMode? DefaultMode { get; private set; }

    public decimal? MinValue { get; private set; }

    public decimal? MaxValue { get; private set; }

    public int ConfigurationVersion { get; private set; }

    public static PreferenceFieldSetting Create(PreferenceConfigurationScope scope, Guid? scopeId, string fieldCode) =>
        new() { Scope = scope, ScopeId = scope == PreferenceConfigurationScope.Platform ? null : scopeId, FieldCode = fieldCode };

    public void Change(PreferenceFieldOverride value, int configurationVersion)
    {
        (Label, HelpText, Placeholder, DisplayOrder, Visible, Enabled, Required, Searchable, Scorable) =
            (value.Label, value.HelpText, value.Placeholder, value.DisplayOrder, value.Visible, value.Enabled, value.Required, value.Searchable, value.Scorable);
        (Modes, Operators, DefaultMode, MinValue, MaxValue, ConfigurationVersion) =
            ([.. value.Modes ?? []], [.. value.Operators ?? []], value.DefaultMode, value.MinValue, value.MaxValue, configurationVersion);
    }

    public PreferenceFieldOverride ToOverride() =>
        new(FieldCode, Label, HelpText, Placeholder, DisplayOrder, Visible, Enabled, Required, Searchable, Scorable, Modes, Operators, DefaultMode, MinValue, MaxValue);
}
