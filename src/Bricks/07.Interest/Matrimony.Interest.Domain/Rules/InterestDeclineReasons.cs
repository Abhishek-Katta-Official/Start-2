using Matrimony.Interest.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Interest.Domain.Rules;

public static class InterestDeclineReasons
{
    public const string NotMyPreference = "NOT_MY_PREFERENCE";
    public const string Location = "LOCATION";
    public const string FamilyDecision = "FAMILY_DECISION";
    public const string AlreadyInTalks = "ALREADY_IN_TALKS";
    public const string Other = "OTHER";

    public const string KindMessage = "They have decided not to take this forward. We wish you the very best.";

    public static readonly IReadOnlyList<string> Codes = [NotMyPreference, Location, FamilyDecision, AlreadyInTalks, Other];

    public static string? Normalize(string? reasonCode) =>
        reasonCode.TrimToNull()?.ToUpperInvariant() switch
        {
            null => null,
            var code when Codes.Contains(code) => code,
            _ => throw new BusinessRuleException("interest.invalid_reason", "Choose one of the listed reasons, or decline without a reason.", [$"allowed={string.Join(',', Codes)}"]),
        };

    public static bool IsHiddenFrom(InterestMessageType messageType, Guid receiverUserId, Guid viewerUserId) =>
        messageType == InterestMessageType.Decline && viewerUserId != receiverUserId;
}
