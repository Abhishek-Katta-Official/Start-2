using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberAdministrationMapper
{
    public static MemberNumberSequenceResponse MapToResponse(this MemberNumberSequence sequence, DateTimeOffset now) =>
        new(sequence.Id, sequence.TenantId, sequence.BranchId, sequence.Prefix, sequence.CurrentValue, sequence.NumberLength, sequence.ResetPeriod.ToString(),
            sequence.LastResetOn, sequence.IsActive, sequence.Format(sequence.CurrentValue + 1, now));

    public static IReadOnlyList<MemberNumberSequenceResponse> MapToResponses(this IEnumerable<MemberNumberSequence> sequences, DateTimeOffset now) =>
        sequences.Select(sequence => sequence.MapToResponse(now)).ToList();

    public static MemberFieldConfigurationResponse MapToResponse(this MemberFieldDefinition field) =>
        new(field.PropertyName, field.Label, field.ControlType, field.Visible, field.Editable, field.Required, field.Placeholder, field.HelpText,
            field.OptionsSource, field.DisplayOrder, field.PermissionCode, field.IsProtected);

    public static IReadOnlyList<MemberFieldConfigurationResponse> MapToResponses(this IEnumerable<MemberFieldDefinition> fields) => fields.Select(field => field.MapToResponse()).ToList();

    public static MemberFieldSettingResponse MapToResponse(this MemberFieldSetting setting) =>
        new(setting.Scope.ToString(), setting.ScopeId, setting.PropertyName, setting.Label, setting.HelpText, setting.Placeholder, setting.DisplayOrder, setting.Visible, setting.Editable, setting.Required);

    public static IReadOnlyList<MemberFieldSettingResponse> MapToResponses(this IEnumerable<MemberFieldSetting> settings) => settings.Select(setting => setting.MapToResponse()).ToList();
}
