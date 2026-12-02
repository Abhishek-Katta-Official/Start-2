using Matrimony.Profile.Domain.Sections;

namespace Matrimony.Profile.Domain.Values;

public sealed record ProfileSnapshot(
    BasicDetails Basic,
    PersonalDetails Personal,
    FamilyDetails Family,
    CareerDetails Career,
    LifestyleDetails Lifestyle,
    HoroscopeDetails Horoscope,
    ContactDetails Contact,
    IReadOnlyList<EducationDetails> Educations);
