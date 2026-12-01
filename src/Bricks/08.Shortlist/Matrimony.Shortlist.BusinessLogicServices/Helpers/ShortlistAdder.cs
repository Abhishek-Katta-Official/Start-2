using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;
using Matrimony.Shortlist.Domain.Rules;
using Matrimony.Shortlist.DTOs.Requests;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public sealed class ShortlistAdder(
    IShortlistEntryRepository entries,
    IShortlistSettingsRepository settings,
    IMatchProfileSource profiles,
    IMembershipTierReader tiers,
    TimeProvider timeProvider)
{
    public async Task AddOrUpdateNoteAsync(Guid ownerUserId, Guid actorUserId, ShortlistEntryRequest request, CancellationToken cancellationToken)
    {
        var existing = await entries.FindAsync(ownerUserId, request.CandidateUserId, cancellationToken);
        if (existing is null)
        {
            await AddNewAsync(ownerUserId, actorUserId, request, cancellationToken);
        }
        existing?.ChangeNote(request.Note);
        await entries.SaveChangesAsync(cancellationToken);
    }

    private async Task AddNewAsync(Guid ownerUserId, Guid actorUserId, ShortlistEntryRequest request, CancellationToken cancellationToken)
    {
        await profiles.EnsurePublishedAsync(request.CandidateUserId, cancellationToken);
        var hasPaidPlan = await tiers.HasPaidPlanAsync(ownerUserId, cancellationToken);
        var limit = (await settings.ReadCurrentAsync(cancellationToken)).LimitFor(hasPaidPlan);
        ShortlistRules.EnsureWithinLimit(await entries.CountForOwnerAsync(ownerUserId, cancellationToken), limit, hasPaidPlan);
        entries.Add(ShortlistEntry.Create(ownerUserId, request.CandidateUserId, request.Note, actorUserId, timeProvider.GetUtcNow()));
    }
}
