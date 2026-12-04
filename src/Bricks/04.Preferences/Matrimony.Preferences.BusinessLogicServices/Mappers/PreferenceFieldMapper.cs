using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;
using Matrimony.Preferences.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceFieldMapper
{
    public static PreferenceFieldResponse MapToResponse(this EffectivePreferenceField field) =>
        new(field.Code, field.Definition.Section.ToString(), field.Label, field.HelpText, field.Placeholder, field.Definition.DataType.ToString(), field.DisplayOrder,
            field.Visible, field.Enabled, field.Required, field.Searchable, field.Scorable, field.Definition.IsSensitive, field.Definition.IsSystem,
            field.Modes.Select(mode => mode.ToString()).ToList(), field.Operators.Select(operation => operation.ToString()).ToList(), field.DefaultMode.ToString(),
            field.Definition.DefaultWeight, field.MinValue, field.MaxValue, field.Definition.Options, field.Definition.Suggestions, field.Definition.Units,
            field.Definition.ParentCode, field.Definition.UnknownPolicy.ToString(), field.IsLockedOff);

    public static IReadOnlyList<PreferenceFieldResponse> MapToResponses(this IEnumerable<EffectivePreferenceField> fields) => fields.Select(field => field.MapToResponse()).ToList();

    public static PreferenceSectionResponse MapToResponse(this PreferenceSectionDefinition section) =>
        new(section.Code.ToString(), section.Label, section.Weight, section.IsRequiredForCompletion, section.DisplayOrder);

    public static PreferenceFieldOverride MapToOverride(this PreferenceFieldOverrideRequest request) =>
        new(request.FieldCode, request.Label.TrimToNull(), request.HelpText.TrimToNull(), request.Placeholder.TrimToNull(), request.DisplayOrder, request.Visible, request.Enabled, request.Required,
            request.Searchable, request.Scorable, ReadList<PreferenceMatchMode>(request.Modes, "Match mode"), ReadList<PreferenceOperator>(request.Operators, "Operator"),
            EnumReader.ReadOptional<PreferenceMatchMode>(request.DefaultMode, "Default mode"), request.MinValue, request.MaxValue);

    public static PreferenceFieldOverrideResponse MapToResponse(this PreferenceFieldSetting setting) =>
        new(setting.FieldCode, setting.Label, setting.HelpText, setting.Placeholder, setting.DisplayOrder, setting.Visible, setting.Enabled, setting.Required, setting.Searchable, setting.Scorable,
            setting.Modes.Select(mode => mode.ToString()).ToList(), setting.Operators.Select(operation => operation.ToString()).ToList(), setting.DefaultMode?.ToString(), setting.MinValue, setting.MaxValue, setting.ConfigurationVersion);

    public static PreferenceConfigurationRevisionResponse MapToResponse(this PreferenceConfigurationRevision revision) =>
        new(revision.Revision, revision.Summary, revision.PublishedByUserId, revision.PublishedOn);

    private static IReadOnlyList<TEnum>? ReadList<TEnum>(IReadOnlyList<string>? values, string label)
        where TEnum : struct, Enum =>
        values is null ? null : values.Select(value => EnumReader.Read<TEnum>(value, label)).Distinct().ToList();
}
