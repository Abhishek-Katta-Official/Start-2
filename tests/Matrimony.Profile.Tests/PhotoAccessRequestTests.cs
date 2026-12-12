using Matrimony.Profile.BusinessLogicServices.Mappers;
using Matrimony.Profile.Domain.Entities;
using Matrimony.Profile.Domain.Enums;
using Matrimony.Profile.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.Profile.Tests.ProfileTestData;

namespace Matrimony.Profile.Tests;

public sealed class PhotoAccessRequestTests
{
    private static readonly Guid Requester = Guid.Parse("00000000-0000-0000-0000-0000000000c1");

    [Theory]
    [InlineData(PhotoAccessRequestStatus.Pending, PhotoAccessRequestStatus.Approved, true)]
    [InlineData(PhotoAccessRequestStatus.Pending, PhotoAccessRequestStatus.Declined, true)]
    [InlineData(PhotoAccessRequestStatus.Pending, PhotoAccessRequestStatus.Withdrawn, true)]
    [InlineData(PhotoAccessRequestStatus.Pending, PhotoAccessRequestStatus.Revoked, false)]
    [InlineData(PhotoAccessRequestStatus.Approved, PhotoAccessRequestStatus.Revoked, true)]
    [InlineData(PhotoAccessRequestStatus.Approved, PhotoAccessRequestStatus.Declined, false)]
    [InlineData(PhotoAccessRequestStatus.Approved, PhotoAccessRequestStatus.Withdrawn, false)]
    [InlineData(PhotoAccessRequestStatus.Declined, PhotoAccessRequestStatus.Approved, false)]
    [InlineData(PhotoAccessRequestStatus.Withdrawn, PhotoAccessRequestStatus.Pending, false)]
    [InlineData(PhotoAccessRequestStatus.Revoked, PhotoAccessRequestStatus.Approved, false)]
    public void TransitionsFollowTheLifecycle(PhotoAccessRequestStatus from, PhotoAccessRequestStatus to, bool expected) =>
        Assert.Equal(expected, PhotoAccessRequestLifecycle.CanMove(from, to));

    [Fact]
    public void NewRequestIsPendingAndOpen()
    {
        var request = NewRequest();
        Assert.Equal((PhotoAccessRequestStatus.Pending, true, Owner, Requester), (request.Status, request.IsOpen, request.OwnerUserId, request.RequesterUserId));
    }

    [Fact]
    public void ApprovingADeclinedRequestIsRefused()
    {
        var request = NewRequest();
        request.Decline(Owner, Now);
        var error = Assert.Throws<BusinessRuleException>(() => request.Approve(Owner, Now));
        Assert.Equal("profile.photo_request_invalid_transition", error.Code);
    }

    [Fact]
    public void ApprovedRequestCanBeRevokedAndIsThenClosed()
    {
        var request = NewRequest();
        request.Approve(Owner, Now);
        request.Revoke(Owner, Now.AddDays(1));
        Assert.Equal((PhotoAccessRequestStatus.Revoked, false, Now.AddDays(1), (Guid?)Owner), (request.Status, request.IsOpen, request.DecidedOn, request.DecidedByUserId));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BlockClosesPendingAndApprovedRequests(bool approveFirst)
    {
        var request = NewRequest();
        if (approveFirst) request.Approve(Owner, Now);
        Assert.Equal((true, PhotoAccessRequestStatus.Revoked), (request.CloseForBlock(Now), request.Status));
    }

    [Fact]
    public void BlockLeavesFinalRequestsAlone()
    {
        var request = NewRequest();
        request.Withdraw(Requester, Now);
        Assert.Equal((false, PhotoAccessRequestStatus.Withdrawn), (request.CloseForBlock(Now), request.Status));
    }

    [Fact]
    public void RequestBelongsToTheOwnerIncomingAndTheRequesterOutgoing()
    {
        var request = NewRequest();
        Assert.Equal((true, true, false, Requester, Owner), (request.BelongsTo(Owner, PhotoRequestDirection.Incoming), request.BelongsTo(Requester, PhotoRequestDirection.Outgoing), request.BelongsTo(Requester, PhotoRequestDirection.Incoming), request.CounterpartOf(PhotoRequestDirection.Incoming), request.CounterpartOf(PhotoRequestDirection.Outgoing)));
    }

    [Theory]
    [InlineData(PhotoAccessRequestStatus.Declined, 29, true)]
    [InlineData(PhotoAccessRequestStatus.Declined, 30, false)]
    [InlineData(PhotoAccessRequestStatus.Revoked, 29, true)]
    [InlineData(PhotoAccessRequestStatus.Revoked, 30, false)]
    [InlineData(PhotoAccessRequestStatus.Withdrawn, 1, false)]
    public void CooldownLastsThirtyDaysAfterADeclineOrRevoke(PhotoAccessRequestStatus status, int daysLater, bool expected) =>
        Assert.Equal(expected, PhotoAccessRequestPolicy.IsCoolingDown(status, Now, Now.AddDays(daysLater)));

    [Fact]
    public void AskingAgainDuringTheCooldownIsRefused()
    {
        var error = Assert.Throws<BusinessRuleException>(() => PhotoAccessRequestPolicy.EnsureCooledDown(PhotoAccessRequestStatus.Declined, Now, Now.AddDays(29)));
        Assert.Equal("profile.photo_request_cooldown", error.Code);
    }

    [Fact]
    public void TenthRequestOfTheDayIsAllowedAndTheEleventhIsNot()
    {
        PhotoAccessRequestPolicy.EnsureWithinDailyLimit(9);
        var error = Assert.Throws<BusinessRuleException>(() => PhotoAccessRequestPolicy.EnsureWithinDailyLimit(10));
        Assert.Equal("profile.photo_request_limit", error.Code);
    }

    [Fact]
    public void TheDayStartsAtMidnightUtc() =>
        Assert.Equal(new DateTimeOffset(2026, 12, 2, 0, 0, 0, TimeSpan.Zero), PhotoAccessRequestPolicy.StartOfDay(new DateTimeOffset(2026, 12, 2, 5, 30, 0, TimeSpan.FromHours(5.5))));

    [Theory]
    [InlineData(null, PhotoRequestStanding.None)]
    [InlineData(PhotoAccessRequestStatus.Pending, PhotoRequestStanding.Pending)]
    [InlineData(PhotoAccessRequestStatus.Approved, PhotoRequestStanding.Approved)]
    [InlineData(PhotoAccessRequestStatus.Declined, PhotoRequestStanding.CoolingDown)]
    [InlineData(PhotoAccessRequestStatus.Withdrawn, PhotoRequestStanding.None)]
    public void StandingFollowsTheLatestRequest(PhotoAccessRequestStatus? status, PhotoRequestStanding expected) =>
        Assert.Equal(expected, PhotoAccessRequestPolicy.ReadStanding(status, Now, Now.AddDays(1)));

    [Theory]
    [InlineData(PhotoAccessRequestStatus.Revoked, PhotoRequestDirection.Outgoing, PhotoAccessRequestStatus.Declined)]
    [InlineData(PhotoAccessRequestStatus.Revoked, PhotoRequestDirection.Incoming, PhotoAccessRequestStatus.Revoked)]
    [InlineData(PhotoAccessRequestStatus.Declined, PhotoRequestDirection.Outgoing, PhotoAccessRequestStatus.Declined)]
    [InlineData(PhotoAccessRequestStatus.Pending, PhotoRequestDirection.Outgoing, PhotoAccessRequestStatus.Pending)]
    [InlineData(PhotoAccessRequestStatus.Approved, PhotoRequestDirection.Outgoing, PhotoAccessRequestStatus.Approved)]
    public void RequesterSeesOneClosedStateForDeclinesAndRevokes(PhotoAccessRequestStatus status, PhotoRequestDirection direction, PhotoAccessRequestStatus expected) =>
        Assert.Equal(expected, PhotoAccessRequestLifecycle.ReportFor(status, direction));

    [Fact]
    public void ABlockOnAPendingRequestLooksLikeADeclineToTheRequester()
    {
        var request = NewRequest();
        request.CloseForBlock(Now);

        Assert.Equal(nameof(PhotoAccessRequestStatus.Declined), request.MapToResponse(PhotoRequestDirection.Outgoing, null, DateOnly.FromDateTime(Now.UtcDateTime)).Status);
        Assert.Equal(nameof(PhotoAccessRequestStatus.Revoked), request.MapToResponse(PhotoRequestDirection.Incoming, null, DateOnly.FromDateTime(Now.UtcDateTime)).Status);
    }

    private static PhotoAccessRequest NewRequest() => PhotoAccessRequest.Create(PublishedProfile(), Requester, Requester, Now);
}
