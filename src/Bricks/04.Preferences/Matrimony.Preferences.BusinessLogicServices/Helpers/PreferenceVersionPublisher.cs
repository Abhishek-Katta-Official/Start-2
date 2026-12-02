using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Enums;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Preferences;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceVersionPublisher(IPreferenceVersionRepository versions, PreferenceChangeRecorder recorder, PreferenceEventWriter events, PreferenceClock clock)
{
    public async Task PublishAsync(PartnerPreference preference, IReadOnlyList<PreferenceCriterion> publishable, PreferencePublication publication, CancellationToken cancellationToken)
    {
        (await versions.FindPublishedAsync(preference.Id, cancellationToken))?.Supersede();
        var before = preference.Status;
        var number = preference.Publish(publishable, clock.Now);
        versions.Add(PreferenceVersion.Publish(preference, publication.ChangeType ?? (number == 1 ? PreferenceChangeType.Created : publication.Actor.ChangeType), publication.ChangeSummary.TrimToNull(), publication.Actor.UserId, clock.Now));
        Announce(preference, publication, before, number);
    }

    private void Announce(PartnerPreference preference, PreferencePublication publication, PreferenceSetStatus before, int number)
    {
        var correlationId = Guid.CreateVersion7();
        recorder.RecordAction(preference, "Published", before.ToString(), $"Version {number}", publication.Actor, publication.Reason, correlationId);
        events.Write(PreferenceEventTypes.PreferenceVersionPublished, preference, preference.PublishedCriteria.Select(criterion => criterion.FieldCode).Distinct().ToList(), correlationId);
        events.Write(PreferenceEventTypes.PreferenceSetActivated, preference, [], correlationId);
    }
}
