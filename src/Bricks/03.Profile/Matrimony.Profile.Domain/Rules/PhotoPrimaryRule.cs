using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Rules;

public static class PhotoPrimaryRule
{
    public static void Apply(IReadOnlyList<ProfileMedia> media, ProfileMedia? preferred)
    {
        var photos = media.Where(item => item.MediaType != ProfileMediaType.Horoscope && item.ApprovalStatus != ApprovalStatus.Rejected).OrderBy(item => item.DisplayOrder).ToList();
        var primary = preferred is not null && photos.Contains(preferred) ? preferred : photos.FirstOrDefault(item => item.IsPrimary) ?? photos.FirstOrDefault();
        foreach (var item in media)
        {
            item.MarkPrimary(item == primary);
        }
    }
}
