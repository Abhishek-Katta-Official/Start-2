using Matrimony.SharedKernel;

namespace Matrimony.Preferences.Domain.Entities;

public sealed class PartnerPreference : AuditableEntity
{
    private PartnerPreference()
    {
    }

    public Guid OwnerUserId { get; private set; }

    public int? MinAge { get; private set; }

    public int? MaxAge { get; private set; }

    public int? MinHeightCm { get; private set; }

    public int? MaxHeightCm { get; private set; }

    public List<string> Religions { get; private set; } = [];

    public List<string> MotherTongues { get; private set; } = [];

    public List<string> Cities { get; private set; } = [];

    public List<string> Educations { get; private set; } = [];

    public List<string> MaritalStatuses { get; private set; } = [];

    public static PartnerPreference Create(Guid ownerUserId) => new() { OwnerUserId = ownerUserId };

    public void Update(
        int? minAge,
        int? maxAge,
        int? minHeightCm,
        int? maxHeightCm,
        IEnumerable<string>? religions,
        IEnumerable<string>? motherTongues,
        IEnumerable<string>? cities,
        IEnumerable<string>? educations,
        IEnumerable<string>? maritalStatuses)
    {
        EnsureRange(minAge, maxAge, 18, 80, "Age");
        EnsureRange(minHeightCm, maxHeightCm, 120, 230, "Height");

        MinAge = minAge;
        MaxAge = maxAge;
        MinHeightCm = minHeightCm;
        MaxHeightCm = maxHeightCm;
        Religions = Clean(religions);
        MotherTongues = Clean(motherTongues);
        Cities = Clean(cities);
        Educations = Clean(educations);
        MaritalStatuses = Clean(maritalStatuses);
    }

    private static void EnsureRange(int? minimum, int? maximum, int lowest, int highest, string label)
    {
        if (minimum is { } low && (low < lowest || low > highest) || maximum is { } high && (high < lowest || high > highest))
        {
            throw new BusinessRuleException("preferences.out_of_range", $"{label} must be between {lowest} and {highest}.");
        }

        if (minimum > maximum)
        {
            throw new BusinessRuleException("preferences.invalid_range", $"Minimum {label.ToLowerInvariant()} cannot be greater than the maximum.");
        }
    }

    private static List<string> Clean(IEnumerable<string>? values) =>
        values?.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList() ?? [];
}
