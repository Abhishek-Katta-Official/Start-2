using Matrimony.SharedKernel.Members;
using Matrimony.SharedKernel.Profiles;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.DTOs.Requests;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class VerificationRequester(IVerificationCaseRepository cases, IVerificationNumberSequence numbers, IProfileClaimReader claims, IMemberPlacementReader placements, VerificationRecorder recorder)
{
    public async Task<VerificationCase> RequestAsync(VerificationActor actor, RequestVerificationRequest request, CancellationToken cancellationToken)
    {
        var type = VerificationTypeCatalogue.RequireEnabled(request.TypeCode);
        VerificationRequestRules.EnsureConsent(request.HasConsent, request.PolicyVersion, VerificationTypeDefinition.PolicyVersion);
        VerificationRequestRules.EnsureCanRequest((await cases.ListByMemberAsync(actor.MemberUserId, cancellationToken)).Where(item => item.TypeCode == type.Code).ToList(), recorder.Now);
        return Track(await CreateAsync(actor, type, cancellationToken), actor);
    }

    public async Task SubmitAsync(VerificationCase item, CancellationToken cancellationToken) =>
        item.Submit(await ReadClaimAsync(item.TypeCode, item.MemberUserId, cancellationToken), await placements.ReadAsync(item.MemberUserId, cancellationToken), recorder.Now);

    public async Task EnsureClaimUnchangedAsync(VerificationCase item, CancellationToken cancellationToken)
    {
        if (await ReadClaimAsync(item.TypeCode, item.MemberUserId, cancellationToken) != item.ClaimValue) throw VerificationErrors.Conflict("The member changed this detail after sending the document. Ask for it again.");
    }

    private async Task<VerificationCase> CreateAsync(VerificationActor actor, VerificationTypeDefinition type, CancellationToken cancellationToken)
    {
        var claim = await ReadClaimAsync(type.Code, actor.MemberUserId, cancellationToken);
        return VerificationCase.Request(await numbers.NextAsync(cancellationToken), actor, await placements.ReadAsync(actor.MemberUserId, cancellationToken), type, claim, recorder.Now);
    }

    private async Task<string> ReadClaimAsync(string typeCode, Guid memberUserId, CancellationToken cancellationToken) =>
        VerificationClaims.Require(typeCode, await claims.FindAsync(memberUserId, cancellationToken));

    private VerificationCase Track(VerificationCase item, VerificationActor actor)
    {
        cases.Add(item);
        recorder.Audit(item, actor.UserId, VerificationAuditActions.Requested, code: item.TypeCode);
        return item;
    }
}
