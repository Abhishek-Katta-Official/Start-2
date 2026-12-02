using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.Preferences.DTOs.Requests;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceActivator(PreferenceFieldResolver fields, PreferenceEligibilityGuard eligibility, PreferenceVersionPublisher publisher, PreferenceTransitions transitions)
{
    public Task ActivateAsync(PartnerPreference preference, PreferenceCommand command, ActivatePreferencesRequest request, CancellationToken cancellationToken) =>
        preference.NeedsNewVersion
            ? PublishAsync(preference, command, request, cancellationToken)
            : transitions.ResumeAsync(preference, command.Actor, request.Reason, cancellationToken);

    private async Task PublishAsync(PartnerPreference preference, PreferenceCommand command, ActivatePreferencesRequest request, CancellationToken cancellationToken)
    {
        await eligibility.EnsureEligibleAsync(preference.OwnerUserId, cancellationToken);
        var effective = await fields.ReadForMemberAsync(preference.OwnerUserId, cancellationToken);
        var publishable = PreferenceActivationRules.Prepare(preference, effective, request.ConfirmExclusions);
        await publisher.PublishAsync(preference, publishable, new PreferencePublication(command.Actor, request.ChangeSummary, request.Reason), cancellationToken);
    }
}
