using Matrimony.SharedKernel.Safety;

namespace Matrimony.Notification.Tests.Fakes;

public sealed class FakeConsentReader : IConsentReader
{
    public HashSet<string> ActivePurposes { get; } = [];

    public bool Throws { get; set; }

    public Task<bool> HasActiveConsentAsync(Guid userId, string purposeCode, CancellationToken cancellationToken) =>
        Throws ? throw new InvalidOperationException("consent store down") : Task.FromResult(ActivePurposes.Contains(purposeCode));

    public Task<IReadOnlyList<string>> ListActivePurposesAsync(Guid userId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<string>>(ActivePurposes.ToList());
}
