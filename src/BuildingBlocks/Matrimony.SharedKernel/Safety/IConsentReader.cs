namespace Matrimony.SharedKernel.Safety;

public interface IConsentReader
{
    Task<bool> HasActiveConsentAsync(Guid userId, string purposeCode, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> ListActivePurposesAsync(Guid userId, CancellationToken cancellationToken);
}
