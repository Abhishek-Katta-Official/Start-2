using Matrimony.Profile.Domain.Entities;

namespace Matrimony.Profile.Domain.Rules;

public static class PhotoOrderRule
{
    public static void Apply(IReadOnlyList<ProfileMedia> photos, IReadOnlyList<Guid> requestedOrder)
    {
        var ordered = photos.OrderBy(photo => requestedOrder.Contains(photo.Id) ? requestedOrder.ToList().IndexOf(photo.Id) : requestedOrder.Count + photo.DisplayOrder).ToList();
        for (var index = 0; index < ordered.Count; index++)
        {
            ordered[index].MoveTo(index);
        }
    }
}
