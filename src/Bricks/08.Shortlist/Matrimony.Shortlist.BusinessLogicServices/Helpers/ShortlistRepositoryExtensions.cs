using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Matching;
using Matrimony.Shortlist.Domain.Entities;
using Matrimony.Shortlist.Domain.Repositories;

namespace Matrimony.Shortlist.BusinessLogicServices.Helpers;

public static class ShortlistRepositoryExtensions
{
    public static async Task<ShortlistSettings> ReadCurrentAsync(this IShortlistSettingsRepository repository, CancellationToken cancellationToken) =>
        await repository.FindCurrentAsync(cancellationToken) ?? ShortlistSettings.CreateDefault();

    public static async Task EnsurePublishedAsync(this IMatchProfileSource profiles, Guid userId, CancellationToken cancellationToken)
    {
        if (await profiles.FindPublishedAsync(userId, cancellationToken) is null)
        {
            throw new BusinessRuleException("shortlist.profile_not_available", "This profile is not available.");
        }
    }

    public static async Task<IReadOnlyDictionary<Guid, MatchProfileSnapshot>> MapPublishedByUserAsync(this IMatchProfileSource profiles, CancellationToken cancellationToken) =>
        (await profiles.ListPublishedAsync(cancellationToken)).ToDictionary(profile => profile.UserId);
}
