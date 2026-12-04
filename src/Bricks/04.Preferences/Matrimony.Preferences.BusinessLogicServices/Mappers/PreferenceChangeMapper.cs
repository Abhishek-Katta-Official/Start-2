using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Mappers;

public static class PreferenceChangeMapper
{
    public static PreferenceChangeResponse MapToResponse(this PreferenceChangeAudit audit, bool redact)
    {
        var hide = redact && PreferenceFieldCatalogue.Find(audit.FieldCode)?.IsSensitive == true;
        return new PreferenceChangeResponse(audit.Id, audit.FieldCode, audit.Action, hide ? PreferenceCriterionResponseMapper.HiddenValue : audit.OldValue, hide ? PreferenceCriterionResponseMapper.HiddenValue : audit.NewValue,
            audit.ChangeSource.ToString(), audit.ChangedByUserId, audit.ChangedOn, audit.VersionNumber, audit.Reason, audit.CorrelationId);
    }
}
