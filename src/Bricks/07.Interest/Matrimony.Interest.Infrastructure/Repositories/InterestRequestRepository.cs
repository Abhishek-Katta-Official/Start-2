using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Repositories;

public sealed class InterestRequestRepository(InterestDbContext context) : IInterestRequestRepository
{
    public InterestRequest Add(InterestRequest entity) => context.InterestRequests.Add(entity).Entity;

    public Task<InterestRequest?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.InterestRequests.FirstOrDefaultAsync(interest => interest.Id == id, cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListForMemberAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.InterestRequests
            .Where(interest => interest.SenderUserId == userId || interest.ReceiverUserId == userId)
            .OrderByDescending(interest => interest.SentOn)
            .ToListAsync(cancellationToken);

    public Task<InterestRequest?> FindOpenBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken) =>
        context.InterestRequests
            .Where(interest => (interest.Status == InterestRequestStatus.Sent || interest.Status == InterestRequestStatus.Accepted)
                && ((interest.SenderUserId == firstUserId && interest.ReceiverUserId == secondUserId) || (interest.SenderUserId == secondUserId && interest.ReceiverUserId == firstUserId)))
            .OrderByDescending(interest => interest.SentOn)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<DateTimeOffset?> FindLastDeclinedOnAsync(Guid senderUserId, Guid receiverUserId, CancellationToken cancellationToken) =>
        context.InterestRequests
            .Where(interest => interest.SenderUserId == senderUserId && interest.ReceiverUserId == receiverUserId && interest.Status == InterestRequestStatus.Declined)
            .MaxAsync(interest => interest.RespondedOn, cancellationToken);

    public Task<int> CountSentSinceAsync(Guid senderUserId, DateTimeOffset since, CancellationToken cancellationToken) =>
        context.InterestRequests.CountAsync(interest => interest.SenderUserId == senderUserId && interest.SentOn >= since, cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListDueForExpiryAsync(DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.InterestRequests
            .Where(interest => interest.Status == InterestRequestStatus.Sent && interest.ExpiresOn <= now)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<InterestRequest>> ListAsync(CancellationToken cancellationToken) =>
        await context.InterestRequests.AsNoTracking().ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
