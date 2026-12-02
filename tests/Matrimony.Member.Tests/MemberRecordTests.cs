using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class MemberRecordTests
{
    [Fact]
    public void AMemberCannotBeRelatedToThemselves()
    {
        var memberId = Guid.NewGuid();
        Assert.Equal("member.self_relationship", Assert.Throws<BusinessRuleException>(() => MemberRelationship.Propose(memberId, memberId, MemberRelationshipType.Sibling, Context())).Code);
    }

    [Fact]
    public void RelationshipsReadReciprocallyFromTheOtherSide()
    {
        var parent = Guid.NewGuid();
        var child = Guid.NewGuid();
        var relationship = MemberRelationship.Propose(parent, child, MemberRelationshipType.Parent, Context());
        Assert.Equal((MemberRelationshipType.Parent, MemberRelationshipType.Child, parent), (relationship.TypeSeenFrom(parent), relationship.TypeSeenFrom(child), relationship.OtherMemberId(child)));
    }

    [Fact]
    public void WithdrawingMarketingConsentKeepsTheOriginalEvidence()
    {
        var memberId = Guid.NewGuid();
        var granted = MemberConsent.Capture(memberId, ConsentType.Marketing, "2026-12", true, ConsentChannel.Web, "registration", Context());
        var withdrawn = MemberConsent.Capture(memberId, ConsentType.Marketing, "2026-12", false, ConsentChannel.Web, null, Context());
        Assert.Equal((true, (DateTimeOffset?)null, false, (DateTimeOffset?)Now), (granted.IsGranted, granted.WithdrawnOn, withdrawn.IsGranted, withdrawn.WithdrawnOn));
    }

    [Theory]
    [InlineData(DeletionRequestStatus.Requested, DeletionReviewDecision.Approve, DeletionRequestStatus.Approved)]
    [InlineData(DeletionRequestStatus.Requested, DeletionReviewDecision.Reject, DeletionRequestStatus.Rejected)]
    [InlineData(DeletionRequestStatus.UnderReview, DeletionReviewDecision.Cancel, DeletionRequestStatus.Cancelled)]
    [InlineData(DeletionRequestStatus.Approved, DeletionReviewDecision.Complete, DeletionRequestStatus.Completed)]
    public void DeletionRequestsMoveThroughReview(DeletionRequestStatus from, DeletionReviewDecision decision, DeletionRequestStatus expected) =>
        Assert.Equal(expected, DeletionRequestRules.Next(from, decision));

    [Fact]
    public void DecidedDeletionRequestsCannotBeReviewedAgain() =>
        Assert.Equal("member.request_not_open", Assert.Throws<BusinessRuleException>(() => DeletionRequestRules.Next(DeletionRequestStatus.Rejected, DeletionReviewDecision.Approve)).Code);

    [Fact]
    public void ClosureRequestsOpenTheClosureLifecycle() =>
        Assert.Equal((LifecycleAction.RequestClosure, LifecycleAction.RequestDeletion), (DeletionRequestRules.LifecycleActionFor(DeletionRequestType.Close), DeletionRequestRules.LifecycleActionFor(DeletionRequestType.Anonymize)));

    [Fact]
    public void TagAssignmentsKeepRemovalHistory()
    {
        var assignment = MemberTagAssignment.Assign(Guid.NewGuid(), Guid.NewGuid(), Context());
        assignment.Remove(Context());
        Assert.Equal((false, Now, (Guid?)Staff), (assignment.IsActive, assignment.RemovedOn!.Value, assignment.RemovedByUserId));
    }

    [Fact]
    public void MergingAMemberIntoItselfIsNotAllowed() =>
        Assert.False(MemberLifecycle.CanMerge(MemberAccountStatus.Merged));
}
