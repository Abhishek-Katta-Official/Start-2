using Matrimony.MemberOnboarding.BusinessLogicServices.Helpers;
using Matrimony.MemberOnboarding.Domain.Entities;
using Matrimony.MemberOnboarding.Domain.Enums;
using Matrimony.MemberOnboarding.Domain.Values;
using Matrimony.SharedKernel.Notifications;

namespace Matrimony.Notification.Tests.Architecture;

public sealed class OnboardingNotificationProducerTests
{
    private static readonly Guid MemberUserId = Guid.NewGuid();

    private static readonly DateTimeOffset Now = new(2026, 12, 24, 9, 0, 0, TimeSpan.Zero);

    private readonly RecordingRequestPublisher publisher = new();

    [Fact]
    public async Task NotifiedStatus_ReachesTheMemberWithStatusAndProgress()
    {
        var request = await PublishAsync(CaseThrough(OnboardingStatus.UnderReview));

        Assert.Equal((NotificationSourceModules.Onboarding, MemberUserId, "onboarding.status_changed", "/onboarding", Now.AddHours(1)), (request.SourceModule, request.RecipientUserId, request.TypeCode, request.DeepLink, request.OccurredOn));
        Assert.Equal(new Dictionary<string, string> { ["status"] = "UnderReview", ["progress"] = "0" }, request.Variables);
    }

    [Fact]
    public async Task RetriedEvaluation_KeepsTheSameSourceEvent()
    {
        var first = await PublishAsync(CaseThrough(OnboardingStatus.UnderReview));
        var retried = await PublishAsync(CaseThrough(OnboardingStatus.UnderReview));

        Assert.Equal(first.SourceEventId, retried.SourceEventId);
    }

    [Fact]
    public async Task ReturningToAStatus_IsANewSourceEvent()
    {
        var first = await PublishAsync(CaseThrough(OnboardingStatus.ResubmissionRequired));
        var second = await PublishAsync(CaseThrough(OnboardingStatus.ResubmissionRequired, OnboardingStatus.UnderReview, OnboardingStatus.ResubmissionRequired));

        Assert.NotEqual(first.SourceEventId, second.SourceEventId);
    }

    [Fact]
    public async Task EarlySteps_AreNotAnnounced()
    {
        await new OnboardingNotifier(publisher).NotifyAsync(CaseThrough(OnboardingStatus.ProfileInProgress), CancellationToken.None);

        Assert.Empty(publisher.Requests);
    }

    private async Task<NotificationRequest> PublishAsync(OnboardingCase onboarding)
    {
        await new OnboardingNotifier(publisher).NotifyAsync(onboarding, CancellationToken.None);
        return publisher.Requests[^1];
    }

    private static OnboardingCase CaseThrough(params OnboardingStatus[] statuses)
    {
        var onboarding = OnboardingCase.Start(MemberUserId, OnboardingChannel.Self, MemberUserId, Now);
        statuses.Select((status, position) => (status, position)).ToList().ForEach(entry => onboarding.ApplyEvaluation(new OnboardingEvaluation([], entry.status, null, null), Now.AddHours(entry.position + 1)));
        return onboarding;
    }
}
