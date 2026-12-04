using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Domain.Entities;

public sealed class SearchFieldSetting : AuditableEntity
{
    private SearchFieldSetting()
    {
    }

    public SearchConfigurationScope Scope { get; private set; }

    public Guid? ScopeId { get; private set; }

    public string FieldCode { get; private set; } = string.Empty;

    public string? Label { get; private set; }

    public string? HelpText { get; private set; }

    public int? DisplayOrder { get; private set; }

    public bool? Visible { get; private set; }

    public bool? Enabled { get; private set; }

    public List<SearchOperator> Operators { get; private set; } = [];

    public decimal? MinValue { get; private set; }

    public decimal? MaxValue { get; private set; }

    public int ConfigurationVersion { get; private set; }

    public static SearchFieldSetting Create(SearchConfigurationScope scope, Guid? scopeId, string fieldCode) =>
        new() { Scope = scope, ScopeId = scope == SearchConfigurationScope.Platform ? null : scopeId, FieldCode = fieldCode };

    public void Change(SearchFieldOverride value, int configurationVersion) =>
        (Label, HelpText, DisplayOrder, Visible, Enabled, Operators, MinValue, MaxValue, ConfigurationVersion) =
            (value.Label, value.HelpText, value.DisplayOrder, value.Visible, value.Enabled, [.. value.Operators ?? []], value.MinValue, value.MaxValue, configurationVersion);

    public SearchFieldOverride ToOverride() => new(FieldCode, Label, HelpText, DisplayOrder, Visible, Enabled, Operators, MinValue, MaxValue);
}
