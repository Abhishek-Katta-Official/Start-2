namespace Matrimony.Integrations.Abstractions.Verification;

public sealed record IdentityDocumentCheck(IdentityDocumentType DocumentType, string FileKey, string FullName, DateOnly? DateOfBirth);
