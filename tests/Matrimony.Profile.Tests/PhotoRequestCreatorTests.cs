using Matrimony.Profile.BusinessLogicServices.Helpers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Rules;
using Matrimony.Profile.Domain.Values;
using Matrimony.SharedKernel;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class PhotoRequestCreatorTests
{
    private static readonly Guid Requester = Guid.Parse("00000000-0000-0000-0000-0000000000c1");

    private static readonly PhotoRequestActor Actor = new(Requester, Requester);

    private static PhotoRequestCreator CreateCreator(FakePhotoAccessRequestRepository requests, FakeProfileUnitOfWork unitOfWork)
    {
        var clock = new ProfileClock(new FixedTimeProvider(Now));
        var gate = new PhotoRequestGate(new FakeMemberProfileRepository(), null!, requests, new FakePrivacyPolicyDecider(), clock);
        var recorder = new PhotoRequestRecorder(new ProfileEventWriter(new FakeProfileOutboxRepository(), clock), new ProfileChangeCommitter(unitOfWork, new FakeBackgroundJobScheduler()));
        return new PhotoRequestCreator(requests, unitOfWork, gate, recorder, clock);
    }

    private static PhotoAccessRequest OpenRequestFor(MemberProfile profile) => PhotoAccessRequest.Create(profile, Requester, Requester, Now);

    [Fact]
    public async Task NewRequestIsSavedOnce()
    {
        var requests = new FakePhotoAccessRequestRepository();
        var unitOfWork = new FakeProfileUnitOfWork();
        var created = await CreateCreator(requests, unitOfWork).FindOrCreateAsync(PublishedProfile(), Actor, CancellationToken.None);
        Assert.Same(requests.Added.Single(), created);
        Assert.Equal((1, 0), (unitOfWork.SaveCalls, unitOfWork.DiscardCalls));
    }

    [Fact]
    public async Task SimultaneousDuplicateReturnsTheOpenRequestSavedByTheOtherCall()
    {
        var profile = PublishedProfile();
        var requests = new FakePhotoAccessRequestRepository { SavedByAnotherCaller = OpenRequestFor(profile) };
        var unitOfWork = new FakeProfileUnitOfWork(ProfileErrors.Conflict());
        var result = await CreateCreator(requests, unitOfWork).FindOrCreateAsync(profile, Actor, CancellationToken.None);
        Assert.Same(requests.SavedByAnotherCaller, result);
        Assert.Equal((1, 2), (unitOfWork.DiscardCalls, requests.FindLatestCalls));
    }

    [Fact]
    public async Task ConflictWithoutAnOpenRequestStillFails()
    {
        var unitOfWork = new FakeProfileUnitOfWork(ProfileErrors.Conflict());
        var failure = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateCreator(new FakePhotoAccessRequestRepository(), unitOfWork).FindOrCreateAsync(PublishedProfile(), Actor, CancellationToken.None));
        Assert.Equal((ProfileErrors.ConflictCode, 1), (failure.Code, unitOfWork.DiscardCalls));
    }

    [Fact]
    public async Task OtherSaveFailuresAreNotRecovered()
    {
        var unitOfWork = new FakeProfileUnitOfWork(ProfileErrors.ConcurrentChange());
        var failure = await Assert.ThrowsAsync<BusinessRuleException>(() => CreateCreator(new FakePhotoAccessRequestRepository(), unitOfWork).FindOrCreateAsync(PublishedProfile(), Actor, CancellationToken.None));
        Assert.Equal(("profile.concurrent_change", 0), (failure.Code, unitOfWork.DiscardCalls));
    }
}
