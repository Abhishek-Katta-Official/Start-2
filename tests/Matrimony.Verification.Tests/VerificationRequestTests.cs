using Matrimony.Integrations.Abstractions.Scanning;
using Matrimony.SharedKernel.Verification;
using Matrimony.Verification.DTOs.Requests;
using static Matrimony.Verification.Tests.VerificationDesk;

namespace Matrimony.Verification.Tests;

public sealed class VerificationRequestTests
{
    private readonly VerificationDesk desk = new();

    [Fact]
    public async Task ADisabledCheckCannotBeRequested() =>
        Assert.Equal("verification.type_disabled", await RefusalAsync(() => desk.RequestAsync(VerificationTypeCodes.GovernmentIdentity)));

    [Fact]
    public async Task ConsentComesBeforeAnyDocument() =>
        Assert.Equal("verification.consent_required", await RefusalAsync(() => desk.Centre.RequestAsync(Self, new RequestVerificationRequest(VerificationTypeCodes.Age, false, "1.0"), CancellationToken.None)));

    [Fact]
    public async Task ConsentToOldWordingIsRefused() =>
        Assert.Equal("verification.conflict", await RefusalAsync(() => desk.Centre.RequestAsync(Self, new RequestVerificationRequest(VerificationTypeCodes.Age, true, "0.9"), CancellationToken.None)));

    [Fact]
    public async Task AnEmptyProfileDetailCannotBeChecked()
    {
        desk.Platform.Claims = desk.Platform.Claims with { Education = null };
        Assert.Equal("verification.claim_missing", await RefusalAsync(() => desk.RequestAsync()));
    }

    [Fact]
    public async Task OnlyOneOpenRequestPerDetail()
    {
        await desk.RequestAsync();
        Assert.Equal("verification.conflict", await RefusalAsync(() => desk.RequestAsync()));
        Assert.Equal("EvidencePending", (await desk.RequestAsync(VerificationTypeCodes.Age)).Status);
    }

    [Theory]
    [InlineData(MalwareScanVerdict.Infected, "verification.file_unsafe")]
    [InlineData(MalwareScanVerdict.Unavailable, "verification.scan_unavailable")]
    public async Task UnscannedOrUnsafeFilesAreNeverStored(MalwareScanVerdict verdict, string code)
    {
        var item = await desk.RequestAsync();
        desk.Scanner.Verdict = verdict;
        Assert.Equal(code, await RefusalAsync(() => desk.Centre.AddEvidenceAsync(Self, item.Id, Pdf(), CancellationToken.None)));
        Assert.Empty(desk.Storage.Files);
    }

    [Fact]
    public async Task AFileThatOnlyPretendsToBeAPdfIsRefused()
    {
        var item = await desk.RequestAsync();
        Assert.Equal("verification.file_type", await RefusalAsync(() => desk.Centre.AddEvidenceAsync(Self, item.Id, new VerificationUpload("fake.pdf", new MemoryStream("<html>"u8.ToArray())), CancellationToken.None)));
    }

    [Fact]
    public async Task NothingCanBeSentWithoutADocument()
    {
        var item = await desk.RequestAsync();
        Assert.Equal("verification.evidence_required", await RefusalAsync(() => desk.Centre.SubmitAsync(Self, item.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task AnotherMemberCannotSeeOrChangeTheCase()
    {
        var item = await desk.RequestAsync();
        Assert.Equal("verification.not_found", await RefusalAsync(() => desk.Centre.WithdrawAsync(new(Guid.NewGuid(), Guid.NewGuid()), item.Id, CancellationToken.None)));
    }

    [Fact]
    public async Task WithdrawingDeletesTheDocumentsAndEndsTheBadge()
    {
        var item = await desk.SubmitAsync();
        await desk.DecideAsync(item.Id, "Approve");
        var withdrawn = await desk.Centre.WithdrawAsync(Self, item.Id, CancellationToken.None);
        Assert.Equal("Withdrawn", withdrawn.Status);
        Assert.Empty(desk.Storage.Files);
        Assert.Empty(await desk.Badges.ListCurrentForAsync(Member, CancellationToken.None));
    }
}
