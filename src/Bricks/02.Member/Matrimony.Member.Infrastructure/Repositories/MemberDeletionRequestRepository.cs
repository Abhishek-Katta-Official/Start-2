using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Member.Infrastructure.Repositories;

public sealed class MemberDeletionRequestRepository(MemberDbContext context) : IMemberDeletionRequestRepository
{
    public MemberDeletionRequest Add(MemberDeletionRequest entity) => context.MemberDeletionRequests.Add(entity).Entity;

    public Task<MemberDeletionRequest?> FindAsync(Guid memberId, Guid requestId, CancellationToken cancellationToken) =>
        context.MemberDeletionRequests.FirstOrDefaultAsync(request => request.MemberId == memberId && request.Id == requestId, cancellationToken);

    public async Task<IReadOnlyList<MemberDeletionRequest>> ListByMemberAsync(Guid memberId, CancellationToken cancellationToken) =>
        await context.MemberDeletionRequests.Where(request => request.MemberId == memberId).OrderByDescending(request => request.RequestedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MemberDeletionRequest>> ListOpenAsync(CancellationToken cancellationToken) =>
        await context.MemberDeletionRequests.AsNoTracking()
            .Where(request => request.Status == DeletionRequestStatus.Requested || request.Status == DeletionRequestStatus.UnderReview || request.Status == DeletionRequestStatus.Approved)
            .OrderBy(request => request.RequestedOn)
            .ToListAsync(cancellationToken);
}
