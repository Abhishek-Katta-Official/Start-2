using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.Domain.Rules;

public static class ProfilePhotoRequirement
{
    public const string FieldCode = "photos.profile";

    public const string FieldLabel = "Profile photo";

    public static bool IsMet(IReadOnlyList<ProfileMedia> media) =>
        media.Any(item => (item.MediaType is ProfileMediaType.ProfilePhoto or ProfileMediaType.GalleryPhoto) && item.ApprovalStatus != ApprovalStatus.Rejected);

    public static ProfileCompletionResult Apply(ProfileCompletionResult completion, IReadOnlyList<ProfileMedia> media) =>
        IsMet(media)
            ? completion
            : completion with { MissingRequired = [.. completion.MissingRequired, new MissingProfileField(FieldCode, FieldLabel)], RequiredCount = completion.RequiredCount + 1 };
}
