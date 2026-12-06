using Matrimony.Chat.BusinessLogicServices.Helpers;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Chat.BusinessLogicServices.Services;

public sealed class ChatCapabilityReader(ChatEligibility eligibility) : IConnectionCapabilityReader
{
    public async Task<ConnectionCapabilities> ReadAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) =>
        new(await eligibility.IsAvailableAsync(memberUserId, otherMemberUserId, cancellationToken), false);
}
