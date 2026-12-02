using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Profile.Infrastructure.Repositories;

public sealed class ProfileDocumentRepository(ProfileDbContext context) : IProfileDocumentRepository
{
    public ProfileDocument Add(ProfileDocument document) => context.ProfileDocuments.Add(document).Entity;

    public void Remove(ProfileDocument document) => context.ProfileDocuments.Remove(document);

    public Task<ProfileDocument?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.ProfileDocuments.FirstOrDefaultAsync(document => document.Id == id, cancellationToken);

    public async Task<IReadOnlyList<ProfileDocument>> ListByProfileAsync(Guid profileId, CancellationToken cancellationToken) =>
        await context.ProfileDocuments.AsNoTracking().Where(document => document.ProfileId == profileId).OrderByDescending(document => document.UploadedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ProfileDocument>> ListPendingAsync(CancellationToken cancellationToken) =>
        await context.ProfileDocuments.AsNoTracking().Where(document => document.ApprovalStatus == ApprovalStatus.Pending).OrderBy(document => document.UploadedOn).ToListAsync(cancellationToken);
}
