using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Rules;
using Matrimony.SharedKernel;
using static Matrimony.PrivacySafety.Tests.PrivacySafetyTestData;

namespace Matrimony.PrivacySafety.Tests;

public sealed class DataSubjectRequestTests
{
    [Fact]
    public void A_request_is_due_within_the_response_window()
    {
        var request = DataSubjectRequest.Receive(Alice, DataSubjectRequestType.Export, null, Now);

        Assert.Equal((DataSubjectRequestStatus.Received, Now.AddDays(DataSubjectRequestLifecycle.ResponseDays)), (request.Status, request.DueOn));
    }

    [Fact]
    public void Rejecting_needs_a_reason()
    {
        var request = DataSubjectRequest.Receive(Alice, DataSubjectRequestType.Erasure, null, Now);

        Assert.Equal("privacy_safety.reason_required", Assert.Throws<BusinessRuleException>(() => request.MoveTo(DataSubjectRequestStatus.Rejected, Moderator, null, Now)).Code);
    }

    [Fact]
    public void A_request_in_progress_can_no_longer_be_cancelled()
    {
        var request = DataSubjectRequest.Receive(Alice, DataSubjectRequestType.Access, null, Now);

        request.MoveTo(DataSubjectRequestStatus.Review, Moderator, null, Now);
        request.MoveTo(DataSubjectRequestStatus.InProgress, Moderator, null, Now);
        Assert.Throws<BusinessRuleException>(() => request.MoveTo(DataSubjectRequestStatus.Cancelled, Alice, null, Now));
    }

    [Fact]
    public void Completing_records_the_completion_time()
    {
        var request = DataSubjectRequest.Receive(Alice, DataSubjectRequestType.Correction, null, Now);

        request.MoveTo(DataSubjectRequestStatus.Review, Moderator, null, Now);
        request.MoveTo(DataSubjectRequestStatus.InProgress, Moderator, null, Now);
        request.MoveTo(DataSubjectRequestStatus.Completed, Moderator, null, Now.AddDays(3));
        Assert.Equal(Now.AddDays(3), request.CompletedOn);
    }
}
