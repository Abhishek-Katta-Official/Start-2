using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationRecordRepository(VerificationDbContext context) : IVerificationRecordRepository
{
    public void Add(VerificationReview review) => context.VerificationReviews.Add(review);

    public void Add(VerificationResult result) => context.VerificationResults.Add(result);

    public void Add(VerificationAppeal appeal) => context.VerificationAppeals.Add(appeal);

    public async Task<IReadOnlyList<VerificationReview>> ListReviewsAsync(Guid caseId, CancellationToken cancellationToken) =>
        await context.VerificationReviews.AsNoTracking().Where(review => review.VerificationCaseId == caseId).OrderBy(review => review.ReviewedOn).ToListAsync(cancellationToken);

    public Task<VerificationAppeal?> FindOpenAppealAsync(Guid caseId, CancellationToken cancellationToken) =>
        context.VerificationAppeals.FirstOrDefaultAsync(appeal => appeal.VerificationCaseId == caseId && appeal.Status == VerificationAppealStatus.Open, cancellationToken);
}
