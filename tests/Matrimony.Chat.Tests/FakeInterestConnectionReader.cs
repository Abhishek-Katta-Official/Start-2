using Matrimony.SharedKernel.Interests;

namespace Matrimony.Chat.Tests;

public sealed class FakeInterestConnectionReader : IInterestConnectionReader
{
    public bool IsConnected { get; set; } = true;

    public Task<bool> AreConnectedAsync(Guid memberUserId, Guid otherMemberUserId, CancellationToken cancellationToken) => Task.FromResult(IsConnected);

    public Task<IReadOnlyList<Guid>> ListConnectedAmongAsync(Guid memberUserId, IReadOnlyCollection<Guid> otherMemberUserIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(IsConnected ? [.. otherMemberUserIds] : []);
}
