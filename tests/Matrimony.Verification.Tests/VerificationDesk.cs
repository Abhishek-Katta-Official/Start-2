using System.Text;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.BusinessLogicServices.Helpers;
using Matrimony.Verification.BusinessLogicServices.Services;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;
using Matrimony.Verification.DTOs.Responses;
using Matrimony.Verification.Tests.Fakes;

namespace Matrimony.Verification.Tests;

public sealed class VerificationDesk
{
    public static readonly Guid Member = Guid.NewGuid();

    public static readonly Guid Reviewer = Guid.NewGuid();

    public static readonly Guid SecondReviewer = Guid.NewGuid();

    public static readonly VerificationActor Self = new(Member, Member);

    public VerificationDesk()
    {
        var recorder = new VerificationRecorder(Store, Store, Time);
        var committer = new VerificationCommitter(Store, Platform);
        var loader = new VerificationCaseLoader(Store, Store, Store, Store, Platform);
        var vault = new EvidenceVault(Storage, Scanner, Time);
        var closer = new VerificationCaseCloser(loader, Store, vault, recorder);
        (Centre, Review, Upkeep, Watcher, Forgetter) = Assemble(recorder, committer, loader, vault, closer);
    }

    public InMemoryVerificationStore Store { get; } = new();

    public InMemoryFileStorage Storage { get; } = new();

    public FakeMalwareScanner Scanner { get; } = new();

    public FakePlatform Platform { get; } = new();

    public MovableTimeProvider Time { get; } = new();

    public VerificationCentreService Centre { get; }

    public VerificationReviewService Review { get; }

    public VerificationUpkeepRunner Upkeep { get; }

    public VerificationClaimWatcher Watcher { get; }

    public VerificationMemberForgetter Forgetter { get; }

    public VerificationStatusReader Badges => new(Store, Time);

    public static VerificationUpload Pdf(string text = "certificate") => new("certificate.pdf", new MemoryStream(Encoding.ASCII.GetBytes($"%PDF-1.7 {text}")));

    public Task<VerificationCaseResponse> RequestAsync(string typeCode = VerificationTypeCodes.Education, VerificationActor? actor = null) =>
        Centre.RequestAsync(actor ?? Self, new RequestVerificationRequest(typeCode, true, "1.0"), CancellationToken.None);

    public async Task<VerificationCaseResponse> SubmitAsync(string typeCode = VerificationTypeCodes.Education, VerificationActor? actor = null)
    {
        var requested = await RequestAsync(typeCode, actor);
        await Centre.AddEvidenceAsync(actor ?? Self, requested.Id, Pdf(), CancellationToken.None);
        return await Centre.SubmitAsync(actor ?? Self, requested.Id, CancellationToken.None);
    }

    public async Task ReadEvidenceAsync(Guid caseId, Guid reviewer)
    {
        await Review.ClaimAsync(reviewer, caseId, CancellationToken.None);
        foreach (var file in Store.Evidence.Where(file => file.VerificationCaseId == caseId).ToList()) await Review.OpenEvidenceAsync(reviewer, caseId, file.Id, CancellationToken.None);
    }

    public async Task<VerificationReviewCaseResponse> DecideAsync(Guid caseId, string decision, string? reasonCode = null, Guid? reviewer = null)
    {
        await ReadEvidenceAsync(caseId, reviewer ?? Reviewer);
        return await Review.DecideAsync(reviewer ?? Reviewer, caseId, new DecideVerificationRequest(decision, reasonCode, null), CancellationToken.None);
    }

    public static async Task<string> RefusalAsync(Func<Task> action) => (await Assert.ThrowsAsync<BusinessRuleException>(action)).Code;

    private (VerificationCentreService, VerificationReviewService, VerificationUpkeepRunner, VerificationClaimWatcher, VerificationMemberForgetter) Assemble(VerificationRecorder recorder, VerificationCommitter committer, VerificationCaseLoader loader, EvidenceVault vault, VerificationCaseCloser closer)
    {
        var requester = new VerificationRequester(Store, Store, Platform, Platform, recorder);
        var writer = new EvidenceWriter(loader, Store, vault, recorder, committer);
        return (
            new VerificationCentreService(Store, Store, Store, loader, requester, writer, closer, recorder, committer),
            new VerificationReviewService(Store, Store, Platform, new VerificationPeople(Platform, Platform), loader, writer, vault, new VerificationDecisionMaker(Store, Store, requester, closer, recorder), recorder, committer),
            new VerificationUpkeepRunner(Store, closer, recorder, committer),
            new VerificationClaimWatcher(Store, Platform, closer, committer),
            new VerificationMemberForgetter(Store, closer, committer));
    }
}
