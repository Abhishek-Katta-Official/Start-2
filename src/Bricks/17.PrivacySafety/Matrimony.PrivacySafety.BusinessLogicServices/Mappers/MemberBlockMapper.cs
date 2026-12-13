using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.PrivacySafety.DTOs.Responses;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Mappers;

public static class MemberBlockMapper
{
    public const string FallbackDisplayName = DisplayNameRules.Fallback;

    public static MemberBlockResponse MapToResponse(this MemberBlock block, IReadOnlyDictionary<Guid, string> displayNames) =>
        new(block.BlockedUserId, ReadDisplayName(displayNames, block.BlockedUserId), block.ReasonCode?.ToString(), block.Reason, block.BlockedOn);

    private static string ReadDisplayName(IReadOnlyDictionary<Guid, string> displayNames, Guid userId) =>
        DisplayNameRules.Choose(null, displayNames.GetValueOrDefault(userId));
}
