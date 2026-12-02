using Matrimony.Member.BusinessLogicServices.Helpers;
using Matrimony.Member.BusinessLogicServices.Interfaces;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Requests;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Services;

public sealed class MemberRegistrationService(
    IMemberRegistrationRepository registrations,
    RegistrationPlanner planner,
    MemberRegistrar registrar,
    MemberDuplicateChecker duplicates,
    MemberAccessGuard guard,
    MemberDetailsReader details,
    MemberChangeCommitter committer,
    MemberClock clock) : IMemberRegistrationService
{
    public async Task<MemberDetailsResponse> RegisterAsync(Guid actorUserId, RegisterMemberRequest request, CancellationToken cancellationToken)
    {
        var repeated = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : await registrations.FindByIdempotencyKeyAsync(actorUserId, request.IdempotencyKey.Trim(), cancellationToken);
        if (repeated is not null) return await ReadDetailsAsync(actorUserId, repeated.MemberId, cancellationToken);
        var member = await registrar.RegisterAsync(await planner.PlanAsync(actorUserId, request, cancellationToken), clock.For(actorUserId), cancellationToken);
        await committer.CommitAsync(cancellationToken);
        return await ReadDetailsAsync(actorUserId, member.Id, cancellationToken);
    }

    public Task<DuplicateCheckResponse> CheckDuplicatesAsync(Guid actorUserId, DuplicateCheckRequest request, CancellationToken cancellationToken) =>
        duplicates.CheckAsync(actorUserId, request, cancellationToken);

    public async Task<MemberRegistrationResponse> FindRegistrationAsync(Guid actorUserId, Guid registrationId, CancellationToken cancellationToken)
    {
        var registration = await registrations.FindAsync(registrationId, cancellationToken) ?? throw MemberErrors.NotFound();
        return await FindMemberRegistrationAsync(actorUserId, registration.MemberId, cancellationToken) ?? throw MemberErrors.NotFound();
    }

    public async Task<MemberRegistrationResponse?> FindMemberRegistrationAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken)
    {
        await guard.RequireAsync(actorUserId, memberId, MemberOperation.ViewHistory, cancellationToken);
        return await details.ReadRegistrationAsync(memberId, cancellationToken);
    }

    private async Task<MemberDetailsResponse> ReadDetailsAsync(Guid actorUserId, Guid memberId, CancellationToken cancellationToken) =>
        await details.ReadAsync(await guard.RequireAsync(actorUserId, memberId, MemberOperation.View, cancellationToken), cancellationToken);
}
