using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.Tests.Fakes;
using Matrimony.SharedKernel;

namespace Matrimony.Search.Tests;

public sealed class CandidateRefreshConflictTests
{
    private static CandidateProjectionBuilder Builder(CountingSearchUnitOfWork unitOfWork)
    {
        var directory = new FakeMemberDirectory();
        return new CandidateProjectionBuilder(new FakeSearchCandidateSource(), directory, directory, new FakeMemberActivityReader(new Dictionary<Guid, DateTimeOffset>()), new FakeActivityVisibilityReader(new Dictionary<Guid, SharedKernel.Safety.ActivityAudience>()), new FakeVerificationStatusReader(), new InMemoryCandidateDocuments(), unitOfWork, new SearchClock(new FixedTimeProvider(SearchTestData.Now)));
    }

    [Fact]
    public async Task RetriesWithFreshStateWhenAnotherRefreshSavedFirst()
    {
        var unitOfWork = new CountingSearchUnitOfWork(conflicts: 2);

        await Builder(unitOfWork).RefreshAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal((3, 2), (unitOfWork.SaveCount, unitOfWork.DiscardCount));
    }

    [Fact]
    public async Task GivesUpAfterTheMaximumAttempts()
    {
        var unitOfWork = new CountingSearchUnitOfWork(conflicts: int.MaxValue);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() => Builder(unitOfWork).RefreshAsync(Guid.NewGuid(), CancellationToken.None));

        Assert.Equal((SearchErrors.ConcurrentChange, SearchUnitOfWorkExtensions.MaximumAttempts), (exception.Code, unitOfWork.SaveCount));
    }

    [Fact]
    public async Task RunsRefreshesOfOneCandidateOneAtATime()
    {
        var (gate, candidateUserId, running, overlapped) = (new CandidateRefreshGate(), Guid.NewGuid(), 0, false);

        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => gate.RunAsync(candidateUserId, async () =>
        {
            overlapped |= Interlocked.Increment(ref running) > 1;
            await Task.Delay(1);
            Interlocked.Decrement(ref running);
        }, CancellationToken.None)));

        Assert.False(overlapped);
    }
}
