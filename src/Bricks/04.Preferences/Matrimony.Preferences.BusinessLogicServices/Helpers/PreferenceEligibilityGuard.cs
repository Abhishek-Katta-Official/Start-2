using Matrimony.Preferences.Domain.Rules;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Preferences.BusinessLogicServices.Helpers;

public sealed class PreferenceEligibilityGuard(IMemberStatusReader statuses, IProfileReferenceReader profiles)
{
    private static readonly string[] IneligibleStatuses = ["Suspended", "ClosureRequested", "DeletionRequested", "Closed", "Merged"];

    public async Task EnsureEligibleAsync(Guid memberUserId, CancellationToken cancellationToken)
    {
        var status = await statuses.FindStatusAsync(memberUserId, cancellationToken);
        if (status is not null && IneligibleStatuses.Contains(status)) throw PreferenceErrors.MemberIneligible(status);
    }

    public async Task<Guid> RequireProfileIdAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await profiles.FindProfileIdAsync(memberUserId, cancellationToken) ?? throw PreferenceErrors.ProfileRequired();

    public Task<Guid?> FindProfileIdAsync(Guid memberUserId, CancellationToken cancellationToken) => profiles.FindProfileIdAsync(memberUserId, cancellationToken);
}
