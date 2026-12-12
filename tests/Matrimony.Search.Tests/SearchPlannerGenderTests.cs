using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;

namespace Matrimony.Search.Tests;

public sealed class SearchPlannerGenderTests
{
    private static readonly SearchPlanner Planner = new(new FakeMatchPreferenceSource(), new SearchFeatureGuard(new OpenFeatureGate()), NullLogger<SearchPlanner>.Instance);

    private static Task<SearchPlan> PlanAsync(SearchContext context, SearchMode mode, params SearchFilter[] filters) =>
        Planner.PlanAsync(new SearchRun(context, mode, filters, SearchSort.RecentlyUpdated, SearchPagingRules.Normalize(1, null)), SearchTestData.PlatformFields, CancellationToken.None);

    [Theory]
    [InlineData(SearchMode.Basic, SearchActorKind.Member)]
    [InlineData(SearchMode.Advanced, SearchActorKind.Delegate)]
    [InlineData(SearchMode.Preference, SearchActorKind.Matchmaker)]
    [InlineData(SearchMode.Combined, SearchActorKind.System)]
    [InlineData(SearchMode.Basic, SearchActorKind.Matchmaker)]
    [InlineData(SearchMode.Preference, SearchActorKind.Member)]
    public async Task AppliesTheOppositeGenderInEveryModeAndMemberContext(SearchMode mode, SearchActorKind kind)
    {
        var plan = await PlanAsync(SearchGenderRuleTests.Context(kind, "Female"), mode);
        var gender = plan.Filters.Single(filter => filter.FieldCode == SearchFieldCodes.Gender);
        Assert.Equal(("Male", true), (gender.Values.Single(), gender.IsSystem));
    }

    [Fact]
    public async Task AppliesNoGenderDefaultToStaffSearches()
    {
        var plan = await PlanAsync(SearchGenderRuleTests.Context(SearchActorKind.Staff, null), SearchMode.Basic);
        Assert.DoesNotContain(plan.Filters, filter => filter.FieldCode == SearchFieldCodes.Gender);
    }

    [Fact]
    public async Task DeduplicatesAManualFilterWithTheDefaultValue()
    {
        var plan = await PlanAsync(SearchGenderRuleTests.Context(SearchActorKind.Member, "Male"), SearchMode.Combined, SearchTestData.Among(SearchFieldCodes.Gender, "Female"));
        Assert.Single(plan.Filters, filter => filter.FieldCode == SearchFieldCodes.Gender);
    }
}
