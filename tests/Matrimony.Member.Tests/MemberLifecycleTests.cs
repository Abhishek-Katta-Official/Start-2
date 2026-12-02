using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Rules;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Members;
using static Matrimony.Member.Tests.MemberTestData;

namespace Matrimony.Member.Tests;

public sealed class MemberLifecycleTests
{
    [Theory]
    [InlineData(MemberAccountStatus.Pending, LifecycleAction.Activate, MemberAccountStatus.Active)]
    [InlineData(MemberAccountStatus.Pending, LifecycleAction.MarkIncomplete, MemberAccountStatus.Incomplete)]
    [InlineData(MemberAccountStatus.Incomplete, LifecycleAction.Activate, MemberAccountStatus.Active)]
    [InlineData(MemberAccountStatus.Active, LifecycleAction.Suspend, MemberAccountStatus.Suspended)]
    [InlineData(MemberAccountStatus.Suspended, LifecycleAction.Reactivate, MemberAccountStatus.Active)]
    [InlineData(MemberAccountStatus.Active, LifecycleAction.Inactivate, MemberAccountStatus.Inactive)]
    [InlineData(MemberAccountStatus.Inactive, LifecycleAction.Reactivate, MemberAccountStatus.Active)]
    [InlineData(MemberAccountStatus.Active, LifecycleAction.RequestClosure, MemberAccountStatus.ClosureRequested)]
    [InlineData(MemberAccountStatus.ClosureRequested, LifecycleAction.Close, MemberAccountStatus.Closed)]
    [InlineData(MemberAccountStatus.Active, LifecycleAction.RequestDeletion, MemberAccountStatus.DeletionRequested)]
    [InlineData(MemberAccountStatus.DeletionRequested, LifecycleAction.Close, MemberAccountStatus.Closed)]
    [InlineData(MemberAccountStatus.ClosureRequested, LifecycleAction.RestoreActive, MemberAccountStatus.Active)]
    public void ApprovedTransitionsReachTheExpectedStatus(MemberAccountStatus from, LifecycleAction action, MemberAccountStatus expected) =>
        Assert.Equal(expected, MemberLifecycle.Resolve(from, action));

    [Theory]
    [InlineData(MemberAccountStatus.Pending, LifecycleAction.Suspend)]
    [InlineData(MemberAccountStatus.Active, LifecycleAction.Close)]
    [InlineData(MemberAccountStatus.Suspended, LifecycleAction.Inactivate)]
    [InlineData(MemberAccountStatus.Active, LifecycleAction.Activate)]
    [InlineData(MemberAccountStatus.Closed, LifecycleAction.Reactivate)]
    public void InvalidTransitionsAreRejected(MemberAccountStatus from, LifecycleAction action) =>
        Assert.Equal("member.invalid_transition", Assert.Throws<BusinessRuleException>(() => MemberLifecycle.Resolve(from, action)).Code);

    [Fact]
    public void SuspendingRecordsHistoryDateAndEvent()
    {
        var member = ActiveMember();
        member.ClearDomainEvents();
        var history = member.Apply(LifecycleAction.Suspend, Reason("FRAUD_CHECK"), Context());
        Assert.Equal((MemberAccountStatus.Active, MemberAccountStatus.Suspended, "FRAUD_CHECK", Now), (history.PreviousStatus!.Value, history.NewStatus, history.ReasonCode, member.SuspendedOn!.Value));
        Assert.Contains(member.DomainEvents, domainEvent => domainEvent is Domain.Events.MemberDomainEvent { EventType: MemberEventTypes.MemberSuspended });
    }

    [Fact]
    public void ClosingStoresTheClosureReason()
    {
        var member = MemberIn(MemberAccountStatus.ClosureRequested);
        member.Apply(LifecycleAction.Close, new("MARRIED", "Found a match"), Context());
        Assert.Equal((MemberAccountStatus.Closed, "MARRIED", "Found a match", true), (member.Status, member.ClosureReasonCode, member.ClosureRemarks, member.IsTerminal));
    }

    [Fact]
    public void ClosedMembersCannotChange()
    {
        var member = MemberIn(MemberAccountStatus.ClosureRequested);
        member.Apply(LifecycleAction.Close, Reason(), Context());
        Assert.Equal("member.terminal", Assert.Throws<BusinessRuleException>(() => member.Apply(LifecycleAction.Reactivate, Reason(), Context())).Code);
    }

    [Fact]
    public void RegistrationRaisesMemberCreated() =>
        Assert.Contains(ActiveMember().DomainEvents, domainEvent => domainEvent is Domain.Events.MemberDomainEvent { EventType: MemberEventTypes.MemberCreated });

    [Fact]
    public void MergingMarksTheSourceAndPointsToTheTarget()
    {
        var member = ActiveMember();
        var target = Guid.NewGuid();
        var history = member.MarkMerged(target, Reason("MERGED"), Context());
        Assert.Equal((MemberAccountStatus.Merged, target, MemberAccountStatus.Merged), (member.Status, member.MergedIntoMemberId!.Value, history.NewStatus));
    }

    [Fact]
    public void LegacyStatusMappingUsesTheLifecycle() =>
        Assert.Equal(
            (LifecycleAction.Reactivate, LifecycleAction.Inactivate, LifecycleAction.Activate),
            (LegacyStatusMapping.ActionTowards(MemberAccountStatus.Suspended, MemberAccountStatus.Active),
             LegacyStatusMapping.ActionTowards(MemberAccountStatus.Active, MemberAccountStatus.Inactive),
             LegacyStatusMapping.ActionTowards(MemberAccountStatus.Pending, MemberAccountStatus.Active)));
}
