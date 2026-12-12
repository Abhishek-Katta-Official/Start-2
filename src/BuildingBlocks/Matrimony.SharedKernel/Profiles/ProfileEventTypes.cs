namespace Matrimony.SharedKernel.Profiles;

public static class ProfileEventTypes
{
    public const string ProfileCreated = "ProfileCreated";
    public const string ProfileSectionUpdated = "ProfileSectionUpdated";
    public const string ProfileCompletionChanged = "ProfileCompletionChanged";
    public const string ProfileSubmittedForReview = "ProfileSubmittedForReview";
    public const string ProfileApproved = "ProfileApproved";
    public const string ProfileRejected = "ProfileRejected";
    public const string ProfilePublished = "ProfilePublished";
    public const string ProfileUnpublished = "ProfileUnpublished";
    public const string ProfileArchived = "ProfileArchived";
    public const string ProfileRestored = "ProfileRestored";
    public const string ProfileVersionRestored = "ProfileVersionRestored";
    public const string ProfilePhotoUploaded = "ProfilePhotoUploaded";
    public const string ProfilePhotoApproved = "ProfilePhotoApproved";
    public const string ProfilePhotoRejected = "ProfilePhotoRejected";
    public const string ProfileDocumentUploaded = "ProfileDocumentUploaded";
    public const string ProfileDocumentReviewed = "ProfileDocumentReviewed";
    public const string PhotoAccessRequested = "PhotoAccessRequested";
    public const string PhotoAccessApproved = "PhotoAccessApproved";
    public const string PhotoAccessDeclined = "PhotoAccessDeclined";
    public const string PhotoAccessRevoked = "PhotoAccessRevoked";
    public const string PhotoAccessWithdrawn = "PhotoAccessWithdrawn";
}
