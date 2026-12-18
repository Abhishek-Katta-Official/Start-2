using Matrimony.SharedKernel.Members;

namespace Matrimony.Chat.Tests;

public sealed class FakeMemberStatusReader : IMemberStatusReader
{
    public Dictionary<Guid, string> Statuses { get; } = [];

    public bool IsUnavailable { get; set; }

    public Task<string?> FindStatusAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        Task.FromResult(Statuses.GetValueOrDefault(memberUserId));

    public Task<IReadOnlyDictionary<Guid, string>> ListStatusesAsync(IReadOnlyCollection<Guid> memberUserIds, CancellationToken cancellationToken) =>
        IsUnavailable
            ? throw new TimeoutException("Member status is unavailable.")
            : Task.FromResult<IReadOnlyDictionary<Guid, string>>(Statuses.Where(entry => memberUserIds.Contains(entry.Key)).ToDictionary());
}
