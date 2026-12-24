using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.Tests.Fakes;

public sealed class InMemoryVerificationStore : IVerificationCaseRepository, IVerificationEvidenceRepository, IVerificationRecordRepository, IVerificationAuditRepository, IVerificationOutboxRepository, IVerificationNumberSequence, IVerificationUnitOfWork
{
    public List<VerificationCase> Cases { get; } = [];

    public List<VerificationEvidence> Evidence { get; } = [];

    public List<VerificationReview> Reviews { get; } = [];

    public List<VerificationResult> Results { get; } = [];

    public List<VerificationAppeal> Appeals { get; } = [];

    public List<VerificationAuditEntry> Audit { get; } = [];

    public List<VerificationOutboxMessage> Outbox { get; } = [];

    public void Add(VerificationCase item) => Cases.Add(item);

    public void Add(VerificationEvidence evidence) => Evidence.Add(evidence);

    public void Remove(VerificationEvidence evidence) => Evidence.Remove(evidence);

    public void Add(VerificationReview review) => Reviews.Add(review);

    public void Add(VerificationResult result) => Results.Add(result);

    public void Add(VerificationAppeal appeal) => Appeals.Add(appeal);

    public void Add(VerificationAuditEntry entry) => Audit.Add(entry);

    public void Add(VerificationOutboxMessage message) => Outbox.Add(message);

    public Task<string> NextAsync(CancellationToken cancellationToken) => Task.FromResult($"VER-{Cases.Count + 1:D6}");

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) => Task.FromResult(0);

    public Task<VerificationCase?> FindAsync(Guid caseId, CancellationToken cancellationToken) => Task.FromResult(Cases.FirstOrDefault(item => item.Id == caseId));

    public Task<IReadOnlyList<VerificationCase>> ListByMemberAsync(Guid memberUserId, CancellationToken cancellationToken) => Select(item => item.MemberUserId == memberUserId);

    public Task<IReadOnlyList<VerificationCase>> ListVerifiedAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken) => Select(item => memberUserIds.Contains(item.MemberUserId) && item.IsCurrent(now));

    public Task<IReadOnlyList<VerificationCase>> ListInScopeAsync(VerificationScopeFilter scope, IReadOnlyCollection<VerificationCaseStatus> statuses, int take, CancellationToken cancellationToken) =>
        Select(item => statuses.Contains(item.Status) && (scope.IsPlatformWide || scope.TenantIds.Contains(item.PlacedTenantId ?? Guid.Empty) || scope.BranchIds.Contains(item.PlacedBranchId ?? Guid.Empty)));

    public Task<IReadOnlyList<VerificationCase>> ListDueToExpireAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) => Select(item => item.Status == VerificationCaseStatus.Verified && item.ValidUntil <= now);

    public Task<IReadOnlyList<VerificationCase>> ListDueForReminderAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        Select(item => item.Status == VerificationCaseStatus.Verified && item.ExpiryReminderSentOn is null && item.ValidUntil <= now + VerificationPolicy.RenewalWindow);

    public Task<IReadOnlyList<VerificationCase>> ListDueForPurgeAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) => Select(item => item.EvidenceRetainedUntil <= now);

    public Task<IReadOnlyList<VerificationEvidence>> ListAsync(IReadOnlyCollection<Guid> caseIds, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<VerificationEvidence>>(Evidence.Where(file => caseIds.Contains(file.VerificationCaseId)).ToList());

    public Task<IReadOnlyList<VerificationReview>> ListReviewsAsync(Guid caseId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<VerificationReview>>(Reviews.Where(review => review.VerificationCaseId == caseId).ToList());

    public Task<VerificationAppeal?> FindOpenAppealAsync(Guid caseId, CancellationToken cancellationToken) =>
        Task.FromResult(Appeals.FirstOrDefault(appeal => appeal.VerificationCaseId == caseId && appeal.Status == VerificationAppealStatus.Open));

    public Task<IReadOnlyList<VerificationAuditEntry>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<VerificationAuditEntry>>(Audit.Where(entry => entry.VerificationCaseId == caseId).ToList());

    public Task<IReadOnlyList<Guid>> ListOpenedEvidenceIdsAsync(Guid caseId, Guid reviewerUserId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Guid>>(Audit.Where(entry => entry.VerificationCaseId == caseId && entry.ActorUserId == reviewerUserId && entry.Action == VerificationAuditActions.EvidenceOpened).Select(entry => entry.EvidenceId!.Value).ToList());

    public Task<IReadOnlyList<VerificationOutboxMessage>> ListPendingAsync(int take, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<VerificationOutboxMessage>>(Outbox);

    private Task<IReadOnlyList<VerificationCase>> Select(Func<VerificationCase, bool> matches) => Task.FromResult<IReadOnlyList<VerificationCase>>(Cases.Where(matches).ToList());
}
