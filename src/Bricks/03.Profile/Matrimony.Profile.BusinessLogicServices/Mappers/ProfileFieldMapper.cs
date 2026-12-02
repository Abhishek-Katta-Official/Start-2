using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Mappers;

public static class ProfileFieldMapper
{
    public static ProfileFieldResponse MapToResponse(this EffectiveProfileField field) =>
        new(field.Code, field.Section.ToString(), field.Definition.Kind.ToString(), field.Label, field.Definition.Label, field.HelpText, field.Placeholder, field.DisplayOrder, field.Visible, field.Editable, field.Required, field.PubliclyVisible, field.Searchable, field.MinValue, field.MaxValue, field.MinLength, field.MaxLength, field.Pattern, field.Definition.IsSensitive, field.Definition.IsProtected, field.Definition.AllowsPublic, field.Definition.OptionsSource);

    public static IReadOnlyList<ProfileFieldResponse> MapToResponses(this IEnumerable<EffectiveProfileField> fields) =>
        fields.Select(field => field.MapToResponse()).ToList();

    public static ProfileFieldOverrideResponse MapToResponse(this ProfileFieldSetting setting) =>
        new(setting.FieldCode, setting.Label, setting.HelpText, setting.Placeholder, setting.DisplayOrder, setting.Visible, setting.Editable, setting.Required, setting.PubliclyVisible, setting.Searchable, setting.MinValue, setting.MaxValue, setting.MinLength, setting.MaxLength, setting.Pattern, setting.UpdatedBy ?? setting.CreatedBy, setting.UpdatedOn ?? setting.CreatedOn);

    public static ProfileFieldOverride MapToOverride(this ProfileFieldOverrideRequest request) =>
        new(request.FieldCode.Trim(), Clean(request.Label), Clean(request.HelpText), Clean(request.Placeholder), request.DisplayOrder, request.Visible, request.Editable, request.Required, request.PubliclyVisible, request.Searchable, request.MinValue, request.MaxValue, request.MinLength, request.MaxLength, Clean(request.Pattern));

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
