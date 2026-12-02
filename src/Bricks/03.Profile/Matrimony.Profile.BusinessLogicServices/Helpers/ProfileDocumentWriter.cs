using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Repositories;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Profiles;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public sealed class ProfileDocumentWriter(IProfileDocumentRepository documents, ProfileLoader loader, ProfileFileStore files, ProfileEventWriter events, ProfileChangeCommitter committer, ProfileClock clock)
{
    public async Task<ProfileDocument> AddAsync(MemberProfile profile, ProfileUpload upload, ProfileActor actor, CancellationToken cancellationToken)
    {
        var existing = await documents.ListByProfileAsync(profile.Id, cancellationToken);
        var file = await files.StoreAsync(upload, ProfileFileStore.DocumentContainer, (type, size) => ProfileMediaRules.EnsureDocument(type, size, existing.Count), cancellationToken);
        var document = documents.Add(ProfileDocument.Upload(profile, EnumReader.ReadOptional<ProfileDocumentType>(upload.Kind, "Document type") ?? ProfileDocumentType.Other, file, actor.UserId, clock.Now));
        events.Write(ProfileEventTypes.ProfileDocumentUploaded, profile, new { DocumentId = document.Id, DocumentType = document.DocumentType.ToString() });
        return document;
    }

    public async Task<ProfileDocument> RequireOwnedAsync(MemberProfile profile, Guid documentId, CancellationToken cancellationToken) =>
        await documents.FindAsync(documentId, cancellationToken) is { } document && document.ProfileId == profile.Id ? document : throw ProfileErrors.MediaNotFound();

    public async Task<ProfileDocumentResponse> DecideAsync(Guid documentId, Action<ProfileDocument> decide, CancellationToken cancellationToken)
    {
        var document = await documents.FindAsync(documentId, cancellationToken) ?? throw ProfileErrors.MediaNotFound();
        decide(document);
        events.Write(ProfileEventTypes.ProfileDocumentReviewed, await loader.RequireByIdAsync(document.ProfileId, cancellationToken), new { DocumentId = document.Id, ApprovalStatus = document.ApprovalStatus.ToString(), document.RejectionReason });
        await committer.CommitAsync(cancellationToken);
        return document.MapToResponse();
    }
}
