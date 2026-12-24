using Matrimony.Verification.Domain.Entities;

namespace Matrimony.Verification.Domain.Repositories;

public interface IVerificationRecordRepository
{
    void Add(VerificationReview review);

    void Add(VerificationResult result);

    void Add(VerificationAppeal appeal);

    Task<IReadOnlyList<VerificationReview>> ListReviewsAsync(Guid caseId, CancellationToken cancellationToken);

    Task<VerificationAppeal?> FindOpenAppealAsync(Guid caseId, CancellationToken cancellationToken);
}
