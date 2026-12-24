using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Tests.Fakes;
using Matrimony.SharedKernel.Safety;
using Matrimony.SharedKernel.Search;

namespace Matrimony.Search.Tests;

public sealed class CandidateProjectionActivityTests
{
    private static SearchCandidateSnapshot Snapshot(Guid ownerUserId) =>
        new(ownerUserId, Guid.NewGuid(), "PRF-9", "Published", 1, "Asha R.", "AR", "Female", new DateOnly(1998, 6, 1), 165, MaritalStatus: null, HasChildren: null, MotherTongue: null, Country: null, State: null, City: "Hyderabad", NativePlace: null, Religion: "Hindu", Community: null, Caste: null, Education: null, EducationField: null, Occupation: null, EmploymentType: null, Industry: null, WorkCountry: null, IncomeRange: null, Diet: null, Smoking: null, Drinking: null, FitnessLevel: null, FamilyType: null, FamilyValues: null, FamilyStatus: null, HasHoroscope: false, Rashi: null, Nakshatra: null, ManglikStatus: null, HasPhoto: false, CompletionPercent: 80, JoinedOn: SearchTestData.Now, UpdatedOn: SearchTestData.Now);

    private static CandidateProjectionBuilder Builder(InMemoryCandidateDocuments documents, SearchCandidateSnapshot[] snapshots, FakeMemberActivityReader activity, FakeActivityVisibilityReader visibility, CountingSearchUnitOfWork unitOfWork)
    {
        var directory = new FakeMemberDirectory();
        return new CandidateProjectionBuilder(new FakeSearchCandidateSource(snapshots), directory, directory, activity, visibility, new FakeVerificationStatusReader(), documents, unitOfWork, new SearchClock(new FixedTimeProvider(SearchTestData.Now)));
    }

    [Fact]
    public async Task FillsActivityAndAudienceWhenARowIsCreated()
    {
        var (ownerUserId, documents, lastActive) = (Guid.NewGuid(), new InMemoryCandidateDocuments(), SearchTestData.Now.AddMinutes(-5));
        var builder = Builder(documents, [Snapshot(ownerUserId)], new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset> { [ownerUserId] = lastActive }), new FakeActivityVisibilityReader(new Dictionary<Guid, ActivityAudience> { [ownerUserId] = ActivityAudience.Connections }), new CountingSearchUnitOfWork());

        await builder.RefreshAsync(ownerUserId, CancellationToken.None);

        var stored = Assert.Single(documents.Stored);
        Assert.Equal((lastActive, ActivityAudience.Connections), (stored.LastActiveOn, stored.ActivityAudience));
    }

    [Fact]
    public async Task RefreshesActivityOfAnExistingRowInTheSameSave()
    {
        var existing = SearchTestData.Document(SearchTestData.Facts());
        var (unitOfWork, activeOn) = (new CountingSearchUnitOfWork(), SearchTestData.Now.AddHours(-1));
        var builder = Builder(new InMemoryCandidateDocuments(existing), [Snapshot(existing.CandidateUserId)], new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset> { [existing.CandidateUserId] = activeOn }), new FakeActivityVisibilityReader(new Dictionary<Guid, ActivityAudience> { [existing.CandidateUserId] = ActivityAudience.Members }), unitOfWork);

        await builder.RefreshAsync(existing.CandidateUserId, CancellationToken.None);

        Assert.Equal((activeOn, ActivityAudience.Members, 1), (existing.LastActiveOn, existing.ActivityAudience, unitOfWork.SaveCount));
    }

    [Fact]
    public async Task LeavesActivityUntouchedWhenTheProfileIsNoLongerPublished()
    {
        var existing = ActivityBandTests.Active(3, ActivityAudience.Members);
        var builder = Builder(new InMemoryCandidateDocuments(existing), [], new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset>()), new FakeActivityVisibilityReader(new Dictionary<Guid, ActivityAudience>()), new CountingSearchUnitOfWork());

        await builder.RefreshAsync(existing.CandidateUserId, CancellationToken.None);

        Assert.Equal((SearchTestData.Now.AddDays(-3), CandidateSearchDocument.RemovedStatus), (existing.LastActiveOn, existing.ProfileStatus));
    }
}
