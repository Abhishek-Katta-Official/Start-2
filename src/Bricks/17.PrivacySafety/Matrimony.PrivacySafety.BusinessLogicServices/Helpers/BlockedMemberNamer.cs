using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel.Directory;
using Matrimony.SharedKernel.Search;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class BlockedMemberNamer(ISearchCandidateSource profiles, IUserDisplayNameReader displayNames)
{
    public async Task<IReadOnlyList<MemberBlockResponse>> MapAsync(IReadOnlyList<MemberBlock> blocks, CancellationToken cancellationToken)
    {
        var names = await ReadNamesAsync(blocks.Select(block => block.BlockedUserId).Distinct().ToList(), cancellationToken);
        return blocks.Select(block => block.MapToResponse(names)).ToList();
    }

    private async Task<IReadOnlyDictionary<Guid, string>> ReadNamesAsync(IReadOnlyList<Guid> userIds, CancellationToken cancellationToken)
    {
        var profileNames = await ReadProfileNamesAsync(userIds, cancellationToken);
        var identityNames = await ReadIdentityNamesAsync(userIds.Where(userId => !profileNames.ContainsKey(userId)).ToList(), cancellationToken);
        return userIds.ToDictionary(userId => userId, userId => DisplayNameRules.Choose(profileNames.GetValueOrDefault(userId), identityNames.GetValueOrDefault(userId)));
    }

    private async Task<Dictionary<Guid, string>> ReadProfileNamesAsync(IReadOnlyList<Guid> userIds, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var userId in userIds)
        {
            if (DisplayNameRules.ReadRealName((await profiles.FindAsync(userId, cancellationToken))?.DisplayName) is { } name) names[userId] = name;
        }
        return names;
    }

    private async Task<IReadOnlyDictionary<Guid, string>> ReadIdentityNamesAsync(IReadOnlyList<Guid> userIds, CancellationToken cancellationToken) =>
        userIds.Count == 0 ? new Dictionary<Guid, string>() : await displayNames.ListDisplayNamesAsync(userIds, cancellationToken);
}
