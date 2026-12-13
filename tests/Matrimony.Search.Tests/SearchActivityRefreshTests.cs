using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.BusinessLogicServices.Services;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Tests.Fakes;
using Matrimony.SharedKernel.Safety;

namespace Matrimony.Search.Tests;

public sealed class SearchActivityRefreshTests
{
    private static SearchActivityRefresher Refresher(InMemoryCandidateDocuments documents, CountingSearchUnitOfWork unitOfWork, FakeMemberActivityReader activity, IReadOnlyDictionary<Guid, ActivityAudience> audiences) =>
        new(activity, new FakeActivityVisibilityReader(audiences), documents, unitOfWork, new SearchClock(new FixedTimeProvider(SearchTestData.Now)));

    [Fact]
    public async Task UpdatesOnlyDocumentsWhoseActivityChanged()
    {
        var (fresh, unchanged) = (ActivityBandTests.Active(10, ActivityAudience.Members), ActivityBandTests.Active(1, ActivityAudience.Members));
        var activity = new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset> { [fresh.CandidateUserId] = SearchTestData.Now, [unchanged.CandidateUserId] = unchanged.LastActiveOn!.Value });
        var unitOfWork = new CountingSearchUnitOfWork();
        var changed = await Refresher(new InMemoryCandidateDocuments(fresh, unchanged), unitOfWork, activity, new Dictionary<Guid, ActivityAudience> { [fresh.CandidateUserId] = ActivityAudience.Members, [unchanged.CandidateUserId] = ActivityAudience.Members }).RefreshAsync([fresh.CandidateUserId, unchanged.CandidateUserId], CancellationToken.None);
        Assert.Equal((1, 1, SearchTestData.Now), (changed, unitOfWork.SaveCount, fresh.LastActiveOn));
    }

    [Fact]
    public async Task ReadsAnOverlappingTwoHourWindow()
    {
        var activity = new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset>());
        var unitOfWork = new CountingSearchUnitOfWork();
        await Refresher(new InMemoryCandidateDocuments(), unitOfWork, activity, new Dictionary<Guid, ActivityAudience>()).RefreshRecentAsync(CancellationToken.None);
        Assert.Equal((SearchTestData.Now.AddHours(-2), 0), (activity.AskedSince, unitOfWork.SaveCount));
    }

    [Fact]
    public async Task WalksTheWindowInBoundedPagesUntilNobodyIsLeft()
    {
        var documents = Enumerable.Range(0, 5).Select(_ => ActivityBandTests.Active(10, ActivityAudience.Members)).ToList();
        var lastActive = documents.Select((document, index) => (document.CandidateUserId, On: SearchTestData.Now.AddMinutes(-index))).ToDictionary(entry => entry.CandidateUserId, entry => entry.On);
        var activity = new FakeMemberActivityReader(lastActive, 2);

        var changed = await Refresher(new InMemoryCandidateDocuments([.. documents]), new CountingSearchUnitOfWork(), activity, new Dictionary<Guid, ActivityAudience>()).RefreshRecentAsync(CancellationToken.None);

        Assert.Equal((5, 4), (changed, activity.AskedSinces.Count));
        Assert.All(documents, document => Assert.Equal(lastActive[document.CandidateUserId], document.LastActiveOn));
    }

    [Fact]
    public async Task EveryPageStartsAfterTheNewestMemberOfThePageBefore()
    {
        var (first, second) = (Guid.NewGuid(), Guid.NewGuid());
        var activity = new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset> { [first] = SearchTestData.Now.AddMinutes(-30), [second] = SearchTestData.Now.AddMinutes(-10) }, 1);

        await Refresher(new InMemoryCandidateDocuments(), new CountingSearchUnitOfWork(), activity, new Dictionary<Guid, ActivityAudience>()).RefreshRecentAsync(CancellationToken.None);

        Assert.Equal([SearchTestData.Now.AddHours(-2), SearchTestData.Now.AddMinutes(-30).AddTicks(1), SearchTestData.Now.AddMinutes(-10).AddTicks(1)], activity.AskedSinces);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(-5, false)]
    public void StopsWhenAPageHasNoMemberStillActive(int minutesFromSince, bool isAdvanced) =>
        Assert.Equal(isAdvanced, ActivityCursor.Advance(SearchTestData.Now, minutesFromSince == 0 ? [SearchTestData.Now] : []) is not null);

    [Fact]
    public async Task IsIdempotent()
    {
        var document = ActivityBandTests.Active(10, ActivityAudience.Members);
        var refresher = Refresher(new InMemoryCandidateDocuments(document), new CountingSearchUnitOfWork(), new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset> { [document.CandidateUserId] = SearchTestData.Now }), new Dictionary<Guid, ActivityAudience> { [document.CandidateUserId] = ActivityAudience.Nobody });
        Assert.Equal((1, 0), (await refresher.RefreshAsync([document.CandidateUserId], CancellationToken.None), await refresher.RefreshAsync([document.CandidateUserId], CancellationToken.None)));
    }

    [Fact]
    public async Task ShowsConnectionsBandsOnlyToConnectedSearchers()
    {
        var (connected, stranger, hidden) = (ActivityBandTests.Active(2, ActivityAudience.Connections), ActivityBandTests.Active(2, ActivityAudience.Connections), ActivityBandTests.Active(2, ActivityAudience.Nobody));
        var bands = await new ActivityBandResolver(new FakeInterestConnectionReader(connected.CandidateUserId)).ResolveAsync(SearchGenderRuleTests.Context(SearchActorKind.Member, "Male"), [connected, stranger, hidden], SearchTestData.Today, CancellationToken.None);
        Assert.Equal([connected.CandidateUserId], bands.Keys);
    }

    [Fact]
    public async Task ChecksConnectionsForAWholePageInOneCall()
    {
        var page = Enumerable.Range(0, 20).Select(_ => ActivityBandTests.Active(2, ActivityAudience.Connections)).ToList();
        var connections = new FakeInterestConnectionReader(page[0].CandidateUserId);
        var bands = await new ActivityBandResolver(connections).ResolveAsync(SearchGenderRuleTests.Context(SearchActorKind.Member, "Male"), page, SearchTestData.Today, CancellationToken.None);
        Assert.Equal((1, 1), (connections.Calls, bands.Count));
    }

    [Fact]
    public async Task SkipsTheConnectionCheckWhenNoBandNeedsIt()
    {
        var connections = new FakeInterestConnectionReader();
        await new ActivityBandResolver(connections).ResolveAsync(SearchGenderRuleTests.Context(SearchActorKind.Member, "Male"), [ActivityBandTests.Active(2, ActivityAudience.Members), ActivityBandTests.Active(40, ActivityAudience.Connections)], SearchTestData.Today, CancellationToken.None);
        Assert.Equal(0, connections.Calls);
    }

    [Fact]
    public async Task ShowsEveryBandToStaff()
    {
        var hidden = ActivityBandTests.Active(2, ActivityAudience.Nobody);
        var bands = await new ActivityBandResolver(new FakeInterestConnectionReader()).ResolveAsync(SearchGenderRuleTests.Context(SearchActorKind.Staff, null), [hidden], SearchTestData.Today, CancellationToken.None);
        Assert.Equal(ActivityBand.ActiveThisWeek, bands[hidden.CandidateUserId]);
    }

    [Theory]
    [InlineData(PrivacySafetyEventTypes.PrivacyPreferencesChanged, 1)]
    [InlineData(PrivacySafetyEventTypes.MemberBlocked, 0)]
    public async Task RefreshesTheSubjectWhenPrivacyPreferencesChange(string eventType, int expected)
    {
        var scheduler = new RecordingJobScheduler();
        await new SearchPrivacySafetySubscriber(scheduler).HandleAsync(new PrivacySafetyEventEnvelope(Guid.NewGuid(), eventType, 1, Guid.NewGuid(), null, null, SearchTestData.Now), CancellationToken.None);
        Assert.Equal(expected, scheduler.Enqueued.Count);
    }
}
