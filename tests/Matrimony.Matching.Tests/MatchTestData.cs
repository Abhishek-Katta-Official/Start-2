using Matrimony.Matching.Domain.Scoring;
using Matrimony.SharedKernel.Matching;

namespace Matrimony.Matching.Tests;

public static class MatchTestData
{
    public static readonly Guid MemberId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public static readonly Guid CandidateId = Guid.Parse("00000000-0000-0000-0000-000000000002");

    public static MatchProfileSnapshot Bride => new(
        MemberId, "Priya R.", "PR", "Female", 28, 160, "NeverMarried", "Hindu", "Telugu", "Hyderabad", "Telangana",
        "B.Tech", "Engineer", "10-15 LPA", "Vegetarian", "Never", "Never", "Nuclear", "Moderate", false, null, null);

    public static MatchProfileSnapshot Groom => new(
        CandidateId, "Arjun K.", "AK", "Male", 30, 175, "NeverMarried", "Hindu", "Telugu", "Hyderabad", "Telangana",
        "B.Tech", "Engineer", "10-15 LPA", "Vegetarian", "Never", "Never", "Nuclear", "Moderate", false, null, null);

    public static MatchPreferenceSnapshot BridePreference => MatchPreferenceSnapshot.Open(MemberId) with
    {
        MinAge = 25,
        MaxAge = 32,
        Cities = ["Hyderabad"],
        Educations = ["MBA"],
        Religions = ["Hindu"],
        MustHaves = [MustHaveCriteria.Age],
    };

    public static MatchProfileSnapshot GroomMatchingOnlyAgeLocationAndCareer => Groom with
    {
        HighestEducation = "B.Tech",
        AnnualIncomeRange = "50+ LPA",
        Diet = "NonVegetarian",
        FamilyValues = "Liberal",
        Religion = "Christian",
    };

    public static MatchParty Party(MatchProfileSnapshot profile, MatchPreferenceSnapshot? preference = null) =>
        new(profile, preference ?? MatchPreferenceSnapshot.Open(profile.UserId));
}
