using Matrimony.Profile.Domain.Enums;

namespace Matrimony.Profile.Domain.Values;

public sealed record SectionCompletion(ProfileSection Section, int Weight, int Percent, IReadOnlyList<string> MissingFieldCodes)
{
    public bool IsComplete => Percent == 100;
}
