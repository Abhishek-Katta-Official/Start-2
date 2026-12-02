namespace Matrimony.Profile.DTOs.Responses;

public sealed record ProfileMediaResponse(
    Guid Id,
    Guid ProfileId,
    Guid OwnerUserId,
    string MediaType,
    string FileName,
    string ContentType,
    long SizeInBytes,
    bool IsPrimary,
    int DisplayOrder,
    string ApprovalStatus,
    string Visibility,
    DateTimeOffset UploadedOn,
    string? RejectionReason,
    string ContentPath);
