using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;

namespace Matrimony.Search.Tests;

public static class SearchTestData
{
    public static readonly DateOnly Today = new(2026, 12, 5);

    public static readonly DateTimeOffset Now = new(2026, 12, 5, 6, 0, 0, TimeSpan.Zero);

    public static IReadOnlyList<EffectiveSearchField> PlatformFields => SearchFieldConfigurationRules.Resolve([]);

    public static CandidateSearchDocument Document(CandidateFacts facts, string profileStatus = CandidateDiscoverability.PublishedStatus, string? memberStatus = "Active")
    {
        var document = CandidateSearchDocument.Create(Guid.NewGuid());
        document.Apply(new CandidateIndexEntry(Guid.NewGuid(), "PRF-1", profileStatus, memberStatus, null, null, "Asha R.", "AR", facts, 1, Now, Now), Now);
        return document;
    }

    public static CandidateFacts Facts(string? religion = "Hindu", string? city = "Hyderabad", int? heightCm = 165, DateOnly? dateOfBirth = null) =>
        CandidateFacts.Empty with { Gender = "Female", Religion = religion, City = city, HeightCm = heightCm, DateOfBirth = dateOfBirth ?? new DateOnly(1998, 6, 1) };

    public static bool Matches(SearchFilter filter, CandidateSearchDocument document) =>
        CandidatePredicates.Build(SearchFieldCatalogue.Find(filter.FieldCode)!, filter, Today).Compile()(document);

    public static SearchFilter Among(string fieldCode, params string[] values) => new(fieldCode, SearchOperator.In, values);

    public static SearchFilter Range(string fieldCode, decimal from, decimal to, bool includeUnknown = false) => new(fieldCode, SearchOperator.Between, [], from, to, includeUnknown);
}
