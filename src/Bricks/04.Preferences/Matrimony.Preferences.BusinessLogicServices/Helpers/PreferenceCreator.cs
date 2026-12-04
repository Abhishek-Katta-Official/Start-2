using Matrimony.Preferences.Domain.Entities;
using Matrimony.Preferences.Domain.Repositories;
using Matrimony.Preferences.Domain.Rules;
using Matrimony.Preferences.Domain.Values;
using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Preferences;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceCreator(IPartnerPreferenceRepository repository, IPreferenceUnitOfWork unitOfWork, PreferenceEligibilityGuard eligibility, PreferenceEventWriter events, PreferenceChangeRecorder recorder)
{
    public async Task<PartnerPreference> CreateAsync(PreferenceCommand command, string? name, string? description, CancellationToken cancellationToken)
    {
        await EnsureNewAsync(command.MemberUserId, cancellationToken);
        var profileId = await eligibility.RequireProfileIdAsync(command.MemberUserId, cancellationToken);
        var preference = repository.Add(PartnerPreference.Create(command.MemberUserId, profileId, await unitOfWork.NextPreferenceNumberAsync(cancellationToken), name.TrimToNull(), description.TrimToNull()));
        Announce(preference, command.Actor);
        return preference;
    }

    public async Task<PartnerPreference> FindOrCreateAsync(PreferenceCommand command, CancellationToken cancellationToken)
    {
        var existing = await repository.FindByOwnerAsync(command.MemberUserId, cancellationToken);
        existing?.EnsureRevision(command.ExpectedRevision);
        return existing ?? await CreateAsync(command, null, null, cancellationToken);
    }

    private async Task EnsureNewAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        if (await repository.FindByOwnerAsync(memberUserId, cancellationToken) is not null) throw PreferenceErrors.AlreadyExists();
        await eligibility.EnsureEligibleAsync(memberUserId, cancellationToken);
    }

    private void Announce(PartnerPreference preference, PreferenceActor actor)
    {
        var correlationId = Guid.CreateVersion7();
        recorder.RecordAction(preference, "Created", null, preference.PreferenceNumber, actor, null, correlationId);
        events.Write(PreferenceEventTypes.PreferenceSetCreated, preference, [], correlationId);
    }
}
