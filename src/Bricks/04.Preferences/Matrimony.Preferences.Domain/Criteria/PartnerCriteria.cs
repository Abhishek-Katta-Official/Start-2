using Matrimony.SharedKernel.Extensions;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Preferences.Domain.Criteria;

public sealed record PartnerCriteria(
    int? MinAge,
    int? MaxAge,
    int? MinHeightCm,
    int? MaxHeightCm,
    List<string> Religions,
    List<string> MotherTongues,
    List<string> Cities,
    List<string> Educations,
    List<string> MaritalStatuses,
    List<string>? MustHaves)
{
    public static PartnerCriteria Empty => new(null, null, null, null, [], [], [], [], [], [.. MustHaveCriteria.Defaults]);

    public IReadOnlyList<string> ListMustHaves() => MustHaves ?? MustHaveCriteria.Defaults;

    public PartnerCriteria Normalized() =>
        this with
        {
            Religions = Religions.CleanDistinct(),
            MotherTongues = MotherTongues.CleanDistinct(),
            Cities = Cities.CleanDistinct(),
            Educations = Educations.CleanDistinct(),
            MaritalStatuses = MaritalStatuses.CleanDistinct(),
            MustHaves = MustHaves.CleanDistinct(),
        };
}
