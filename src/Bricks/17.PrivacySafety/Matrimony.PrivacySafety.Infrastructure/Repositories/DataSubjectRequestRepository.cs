using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class DataSubjectRequestRepository(PrivacySafetyDbContext context) : IDataSubjectRequestRepository
{
    private static readonly DataSubjectRequestStatus[] FinalStatuses = [DataSubjectRequestStatus.Completed, DataSubjectRequestStatus.Rejected, DataSubjectRequestStatus.Cancelled];

    public void Add(DataSubjectRequest request) => context.DataSubjectRequests.Add(request);

    public Task<DataSubjectRequest?> FindAsync(Guid requestId, CancellationToken cancellationToken) =>
        context.DataSubjectRequests.FirstOrDefaultAsync(request => request.Id == requestId, cancellationToken);

    public async Task<IReadOnlyList<DataSubjectRequest>> ListBySubjectAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        await context.DataSubjectRequests.AsNoTracking()
            .Where(request => request.SubjectUserId == subjectUserId)
            .OrderByDescending(request => request.RequestedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<DataSubjectRequest>> ListOpenAsync(int take, CancellationToken cancellationToken) =>
        await context.DataSubjectRequests.AsNoTracking()
            .Where(request => !FinalStatuses.Contains(request.Status))
            .OrderBy(request => request.DueOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public Task<bool> HasOpenAsync(Guid subjectUserId, DataSubjectRequestType requestType, CancellationToken cancellationToken) =>
        context.DataSubjectRequests.AnyAsync(
            request => request.SubjectUserId == subjectUserId && request.RequestType == requestType && !FinalStatuses.Contains(request.Status),
            cancellationToken);
}
