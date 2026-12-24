using Matrimony.SharedKernel.Authorization;
using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.DTOs.Requests;
using static Matrimony.Verification.Tests.VerificationDesk;

namespace Matrimony.Verification.Tests;

public sealed class VerificationReviewTests
{
    private readonly VerificationDesk desk = new();

    [Fact]
    public async Task UploadingAloneNeverGivesABadge()
    {
        await desk.SubmitAsync();
        Assert.Empty(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
    }

    [Fact]
    public async Task AnApprovedCheckSaysWhatWasCheckedHowAndWhen()
    {
        var item = await desk.SubmitAsync();
        await desk.DecideAsync(item.Id, "Approve");
        var badge = Assert.Single(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
        Assert.Equal(("Education checked", desk.Time.Now), (badge.Label, badge.VerifiedOn));
        Assert.Contains("did not contact the institution", badge.ScopeStatement);
        Assert.Equal(("Verified", "1.0", "Masters, Physics"), (desk.Store.Results[0].Outcome, desk.Store.Results[0].PolicyVersion, desk.Store.Results[0].ClaimValue));
    }

    [Fact]
    public async Task ApprovalNeedsEveryDocumentOpened()
    {
        var item = await desk.SubmitAsync();
        await desk.Review.ClaimAsync(Reviewer, item.Id, CancellationToken.None);
        Assert.Equal("verification.evidence_not_opened", await RefusalAsync(() => desk.Review.DecideAsync(Reviewer, item.Id, new DecideVerificationRequest("Approve", null, null), CancellationToken.None)));
    }

    [Fact]
    public async Task EveryDocumentViewIsRecorded()
    {
        var item = await desk.SubmitAsync();
        await desk.ReadEvidenceAsync(item.Id, Reviewer);
        Assert.Contains(await desk.Review.ListAuditAsync(Reviewer, item.Id, CancellationToken.None), entry => entry.Action == VerificationAuditActions.EvidenceOpened);
    }

    [Fact]
    public async Task OnlyTheAssignedReviewerOpensDocuments()
    {
        var item = await desk.SubmitAsync();
        await desk.Review.ClaimAsync(Reviewer, item.Id, CancellationToken.None);
        Assert.Equal("verification.reviewer_conflict", await RefusalAsync(() => desk.Review.OpenEvidenceAsync(SecondReviewer, item.Id, desk.Store.Evidence[0].Id, CancellationToken.None)));
        Assert.Equal("verification.conflict", await RefusalAsync(() => desk.Review.ClaimAsync(SecondReviewer, item.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task AnAbandonedReviewCanBeTakenOverAfterADay()
    {
        var item = await desk.SubmitAsync();
        await desk.Review.ClaimAsync(Reviewer, item.Id, CancellationToken.None);
        desk.Time.Now += TimeSpan.FromHours(25);
        Assert.True((await desk.Review.ClaimAsync(SecondReviewer, item.Id, CancellationToken.None)).IsAssignedToMe);
    }

    [Fact]
    public async Task StaffWhoUploadedForTheMemberCannotReview()
    {
        var item = await desk.SubmitAsync(actor: new(Reviewer, Member));
        Assert.Equal("verification.reviewer_conflict", await RefusalAsync(() => desk.Review.ClaimAsync(Reviewer, item.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task ReviewersOutsideTheBureauSeeNothing()
    {
        desk.Platform.Placement = new MemberPlacement(Guid.NewGuid(), Guid.NewGuid());
        desk.Platform.Scopes[Reviewer] = new StaffScope(false, [Guid.NewGuid()], [], null, null);
        var item = await desk.SubmitAsync();
        Assert.Empty(await desk.Review.ListQueueAsync(Reviewer, CancellationToken.None));
        Assert.Equal("verification.not_found", await RefusalAsync(() => desk.Review.OpenAsync(Reviewer, item.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task TheQueueNamesTheMemberFromTheProfile()
    {
        await desk.SubmitAsync();
        Assert.Equal("Asha R.", Assert.Single(await desk.Review.ListQueueAsync(Reviewer, CancellationToken.None)).MemberName);
    }

    [Fact]
    public async Task RefusalsNeedAListedReason()
    {
        var item = await desk.SubmitAsync();
        await desk.ReadEvidenceAsync(item.Id, Reviewer);
        Assert.Equal("verification.reason_required", await RefusalAsync(() => desk.Review.DecideAsync(Reviewer, item.Id, new DecideVerificationRequest("Reject", "SUSPICIOUS", null), CancellationToken.None)));
    }

    [Fact]
    public async Task RefusalsAreExplainedToTheMember()
    {
        var item = await desk.SubmitAsync();
        await desk.ReadEvidenceAsync(item.Id, Reviewer);
        await desk.Review.DecideAsync(Reviewer, item.Id, new DecideVerificationRequest("Reject", VerificationReasonCodes.DetailsDoNotMatch, "Looks edited"), CancellationToken.None);
        var shown = Assert.Single((await desk.Centre.OpenAsync(Member, CancellationToken.None)).Cases);
        Assert.Equal(VerificationReasonCodes.Explain(VerificationReasonCodes.DetailsDoNotMatch), shown.StatusMessage);
        Assert.Contains(VerificationActionRules.Appeal, shown.AvailableActions);
    }

    [Fact]
    public async Task AskingForMoreSendsTheCheckBackToTheMember()
    {
        var item = await desk.SubmitAsync();
        await desk.DecideAsync(item.Id, "RequestMoreInformation", VerificationReasonCodes.DocumentUnreadable);
        var shown = Assert.Single((await desk.Centre.OpenAsync(Member, CancellationToken.None)).Cases);
        Assert.Equal("EvidencePending", shown.Status);
        Assert.Contains(VerificationActionRules.AddEvidence, shown.AvailableActions);
    }

    [Fact]
    public async Task ApprovalIsRefusedWhenTheProfileChangedMeanwhile()
    {
        var item = await desk.SubmitAsync();
        desk.Platform.Claims = desk.Platform.Claims with { Education = "Doctorate" };
        Assert.Equal("verification.conflict", await RefusalAsync(() => desk.DecideAsync(item.Id, "Approve")));
    }

    [Fact]
    public async Task AnAppealGoesToADifferentReviewer()
    {
        var item = await desk.SubmitAsync();
        await desk.DecideAsync(item.Id, "Reject", VerificationReasonCodes.DocumentUnreadable);
        await desk.Centre.AppealAsync(Self, item.Id, new AppealVerificationRequest("The seal is readable."), CancellationToken.None);
        Assert.Equal("verification.reviewer_conflict", await RefusalAsync(() => desk.Review.ClaimAsync(Reviewer, item.Id, CancellationToken.None)));
        await desk.DecideAsync(item.Id, "Approve", reviewer: SecondReviewer);
        Assert.Single(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
    }

    [Fact]
    public async Task ADecisionCanBeAppealedOnlyOnce()
    {
        var item = await desk.SubmitAsync();
        await desk.DecideAsync(item.Id, "MarkInconclusive", VerificationReasonCodes.CouldNotConfirm);
        await desk.Centre.AppealAsync(Self, item.Id, new AppealVerificationRequest("Please look again."), CancellationToken.None);
        await desk.DecideAsync(item.Id, "Reject", VerificationReasonCodes.CouldNotConfirm, SecondReviewer);
        Assert.Equal("verification.appeal_unavailable", await RefusalAsync(() => desk.Centre.AppealAsync(Self, item.Id, new AppealVerificationRequest("Again."), CancellationToken.None)));
    }
}
