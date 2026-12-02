using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.BusinessLogicServices.Interfaces;
using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Services;

public sealed class ProfileDocumentService(IProfileDocumentRepository documents, ProfileLoader loader, ProfileDocumentWriter writer, ProfileAccessResolver access, ProfileFileStore files, ProfileChangeCommitter committer, ProfileClock clock) : IProfileDocumentService
{
    public async Task<IReadOnlyList<ProfileDocumentResponse>> ListAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await documents.ListByProfileAsync((await loader.RequireAsync(memberUserId, cancellationToken)).Id, cancellationToken)).MapToResponses();

    public async Task<ProfileDocumentResponse> UploadAsync(ProfileCommand command, ProfileUpload upload, CancellationToken cancellationToken)
    {
        var document = await writer.AddAsync(await loader.FindOrCreateAsync(command, cancellationToken), upload, command.Actor, cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return document.MapToResponse();
    }

    public async Task<IReadOnlyList<ProfileDocumentResponse>> DeleteAsync(ProfileCommand command, Guid documentId, CancellationToken cancellationToken)
    {
        var document = await writer.RequireOwnedAsync(await loader.RequireAsync(command.MemberUserId, cancellationToken), documentId, cancellationToken);
        documents.Remove(document);
        await committer.CommitAsync(cancellationToken);
        await files.DeleteAsync(document.StorageKey, cancellationToken);
        return await ListAsync(command.MemberUserId, cancellationToken);
    }

    public async Task<ProfileFileContent> OpenAsync(Guid documentId, Guid viewerUserId, CancellationToken cancellationToken)
    {
        var document = await documents.FindAsync(documentId, cancellationToken) ?? throw ProfileErrors.MediaNotFound();
        await access.EnsureCanViewDocumentAsync(document, viewerUserId, cancellationToken);
        return new ProfileFileContent(await files.OpenAsync(document.StorageKey, cancellationToken), document.ContentType, document.FileName);
    }

    public async Task<IReadOnlyList<ProfileDocumentResponse>> ListReviewQueueAsync(CancellationToken cancellationToken) =>
        (await documents.ListPendingAsync(cancellationToken)).MapToResponses();

    public Task<ProfileDocumentResponse> ApproveAsync(Guid documentId, Guid reviewerUserId, CancellationToken cancellationToken) =>
        writer.DecideAsync(documentId, document => document.Approve(reviewerUserId, clock.Now), cancellationToken);

    public Task<ProfileDocumentResponse> RejectAsync(Guid documentId, Guid reviewerUserId, RejectProfileRequest request, CancellationToken cancellationToken) =>
        writer.DecideAsync(documentId, document => document.Reject(reviewerUserId, ProfileReviewRules.RequireReason(request.Reason), clock.Now), cancellationToken);
}
