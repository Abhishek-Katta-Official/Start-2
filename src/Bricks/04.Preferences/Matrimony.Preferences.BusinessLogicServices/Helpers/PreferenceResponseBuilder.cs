using Matrimony.Preferences.BusinessLogicServices.Mappers;
using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Responses;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceResponseBuilder(PreferenceFieldResolver fields, PreferenceAccessGuard access, PreferenceClock clock)
{
    public async Task<PreferenceSetResponse> BuildAsync(PartnerPreference preference, PreferenceCommand command, CancellationToken cancellationToken)
    {
        var effective = await fields.ReadForMemberAsync(preference.OwnerUserId, cancellationToken);
        var redact = !await access.SeesSensitiveAsync(command.Actor, cancellationToken);
        return preference.MapToResponse(PreferenceEvaluator.Evaluate(preference.Criteria, effective), redact, clock.Now);
    }

    public async Task<PreferenceValidationResponse> ValidateAsync(PartnerPreference preference, CancellationToken cancellationToken)
    {
        var effective = await fields.ReadForMemberAsync(preference.OwnerUserId, cancellationToken);
        var evaluation = PreferenceEvaluator.Evaluate(preference.Criteria, effective);
        return evaluation.MapToValidation(PreferenceActivationRules.ListIncreasedExclusions(preference, PreferenceEvaluator.ListPublishable(preference.Criteria, effective)));
    }
}
