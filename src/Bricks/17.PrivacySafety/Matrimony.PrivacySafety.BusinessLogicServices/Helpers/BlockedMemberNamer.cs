using Matrimony.PrivacySafety.BusinessLogicServices.Mappers;
using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.DTOs.Responses;
using Matrimony.SharedKernel.Directory;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Helpers;

public sealed class BlockedMemberNamer(IUserDisplayNameReader displayNames)
{
    public async Task<IReadOnlyList<MemberBlockResponse>> MapAsync(IReadOnlyList<MemberBlock> blocks, CancellationToken cancellationToken)
    {
        var names = await ReadNamesAsync(blocks, cancellationToken);
        return blocks.Select(block => block.MapToResponse(names)).ToList();
    }

    private async Task<IReadOnlyDictionary<Guid, string>> ReadNamesAsync(IReadOnlyList<MemberBlock> blocks, CancellationToken cancellationToken) =>
        blocks.Count == 0
            ? new Dictionary<Guid, string>()
            : await displayNames.ListDisplayNamesAsync(blocks.Select(block => block.BlockedUserId).Distinct().ToList(), cancellationToken);
}
