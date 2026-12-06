using Matrimony.PrivacySafety.BusinessLogicServices.Helpers;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.PrivacySafety.BusinessLogicServices.Services;

public sealed class ConsentReader(IConsentRecordRepository records, TimeProvider timeProvider) : IConsentReader
{
    public async Task<bool> HasActiveConsentAsync(Guid userId, string purposeCode, CancellationToken cancellationToken) =>
        (await ListActivePurposesAsync(userId, cancellationToken)).Contains(purposeCode, StringComparer.OrdinalIgnoreCase);

    public async Task<IReadOnlyList<string>> ListActivePurposesAsync(Guid userId, CancellationToken cancellationToken) =>
        (await records.ListBySubjectAsync(userId, cancellationToken)).ListActivePurposeCodes(timeProvider.GetUtcNow());
}
