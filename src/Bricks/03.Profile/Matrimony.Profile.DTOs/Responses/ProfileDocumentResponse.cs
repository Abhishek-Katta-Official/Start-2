namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileDocumentResponse(
    Guid Id,
    Guid ProfileId,
    Guid OwnerUserId,
    string DocumentType,
    string FileName,
    string ContentType,
    long SizeInBytes,
    string ApprovalStatus,
    DateTimeOffset UploadedOn,
    DateTimeOffset? ReviewedOn,
    string? RejectionReason,
    string ContentPath);
