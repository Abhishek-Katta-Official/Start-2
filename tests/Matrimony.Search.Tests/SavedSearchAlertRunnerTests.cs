using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.BusinessLogicServices.Services;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.Tests.Fakes;
using Matrimony.SharedKernel.Notifications;
using Matrimony.SharedKernel.Search;
using Microsoft.Extensions.Logging.Abstractions;

namespace Matrimony.Search.Tests;

public sealed class SavedSearchAlertRunnerTests
{
    private static readonly Guid Owner = Guid.NewGuid();

    private static readonly Guid OtherOwner = Guid.NewGuid();

    private readonly InMemoryCandidateDocuments documents = new(SearchTestData.Document(SearchTestData.Facts()), SearchTestData.Document(SearchTestData.Facts()));

    [Fact]
    public async Task NewMatches_AreRequestedForTheOwnerWithTheSearchNameAndCount()
    {
        var (publisher, savedSearch) = (new FlakyNotificationRequestPublisher(), AlertedBefore(Owner));
        await Runner(publisher, SearchTestData.Now, savedSearch).AlertAsync(CancellationToken.None);

        var request = Assert.Single(publisher.Requests);
        Assert.Equal((NotificationSourceModules.Search, Owner, "search.new_matches", "/search"), (request.SourceModule, request.RecipientUserId, request.TypeCode, request.DeepLink));
        Assert.Equal(new Dictionary<string, string> { ["savedSearchId"] = savedSearch.Id.ToString(), ["savedSearchName"] = "Doctors", ["newMatchCount"] = "2" }, request.Variables);
    }

    [Fact]
    public async Task FirstRun_OnlyRemembersTheCurrentMatches()
    {
        var (publisher, savedSearch) = (new FlakyNotificationRequestPublisher(), Search(Owner));
        await Runner(publisher, SearchTestData.Now, savedSearch).AlertAsync(CancellationToken.None);

        Assert.Empty(publisher.Requests);
        Assert.Equal((2, SearchTestData.Now), (savedSearch.KnownCandidateIds.Count, savedSearch.LastAlertedOn));
    }

    [Fact]
    public async Task SourceEvent_IsTheSameWithinADayAndNewTheNextDay()
    {
        var (publisher, savedSearch) = (new FlakyNotificationRequestPublisher(), AlertedBefore(Owner));
        foreach (var now in new[] { SearchTestData.Now, SearchTestData.Now.AddHours(1), SearchTestData.Now.AddDays(1) })
        {
            savedSearch.RecordAlert([], SearchTestData.Now.AddDays(-2));
            await Runner(publisher, now, savedSearch).AlertAsync(CancellationToken.None);
        }

        Assert.Equal(publisher.Requests[0].SourceEventId, publisher.Requests[1].SourceEventId);
        Assert.NotEqual(publisher.Requests[0].SourceEventId, publisher.Requests[2].SourceEventId);
    }

    [Fact]
    public async Task FailedRequest_KeepsThatSearchDueAndAlertsTheOthers()
    {
        var (publisher, failing, healthy) = (new FlakyNotificationRequestPublisher(Owner), AlertedBefore(Owner), AlertedBefore(OtherOwner));
        await Runner(publisher, SearchTestData.Now, failing, healthy).AlertAsync(CancellationToken.None);

        Assert.Equal(OtherOwner, Assert.Single(publisher.Requests).RecipientUserId);
        Assert.Equal((SearchTestData.Now.AddDays(-2), SearchTestData.Now), (failing.LastAlertedOn, healthy.LastAlertedOn));
    }

    private static SavedSearch Search(Guid ownerUserId) =>
        SavedSearch.Create(ownerUserId, ownerUserId, new SavedSearchDefinition("Doctors", null, SearchMode.Basic, [], SearchSort.RecentlyUpdated, AlertFrequency.Daily));

    private static SavedSearch AlertedBefore(Guid ownerUserId)
    {
        var savedSearch = Search(ownerUserId);
        savedSearch.RecordAlert([], SearchTestData.Now.AddDays(-2));
        return savedSearch;
    }

    private SavedSearchAlertRunner Runner(INotificationRequestPublisher publisher, DateTimeOffset now, params SavedSearch[] savedSearches)
    {
        var clock = new SearchClock(new FixedTimeProvider(now));
        return new SavedSearchAlertRunner(new FakeSavedSearchRepository(savedSearches), new CountingSearchUnitOfWork(), Lister(clock), publisher, clock, NullLogger<SavedSearchAlertRunner>.Instance);
    }

    private SavedSearchMatchLister Lister(SearchClock clock)
    {
        var contexts = new SearchContextResolver(null!, null!, null!, new FakeMemberDirectory(), new FakeSearchCandidateSource(Snapshot(Owner), Snapshot(OtherOwner)));
        var planner = new SearchPlanner(new FakeMatchPreferenceSource(), new SearchFeatureGuard(new OpenFeatureGate()), NullLogger<SearchPlanner>.Instance);
        var finder = new CandidateFinder(documents, new CandidateExclusionReader(new FakePrivacyPolicyDecider(), new FakeInterestHistoryReader()), null!, clock);
        return new SavedSearchMatchLister(contexts, new SearchFieldResolver(new FakeSearchFieldSettingRepository()), planner, finder, documents);
    }

    private static SearchCandidateSnapshot Snapshot(Guid ownerUserId) =>
        new(ownerUserId, Guid.NewGuid(), "PRF-9", "Published", 1, "Arun K.", "AK", "Male", new DateOnly(1995, 6, 1), 175, MaritalStatus: null, HasChildren: null, MotherTongue: null, Country: null, State: null, City: null, NativePlace: null, Religion: null, Community: null, Caste: null, Education: null, EducationField: null, Occupation: null, EmploymentType: null, Industry: null, WorkCountry: null, IncomeRange: null, Diet: null, Smoking: null, Drinking: null, FitnessLevel: null, FamilyType: null, FamilyValues: null, FamilyStatus: null, HasHoroscope: false, Rashi: null, Nakshatra: null, ManglikStatus: null, HasPhoto: false, CompletionPercent: 80, JoinedOn: SearchTestData.Now, UpdatedOn: SearchTestData.Now);
}
