using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.Domain.Values;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class RegistrationPlanner(IMemberRegistrationRepository registrations, RegistrationSubjectResolver subjects, RegistrationBureauResolver bureau)
{
    public async Task<RegistrationPlan> PlanAsync(Guid actorUserId, RegisterMemberRequest request, CancellationToken cancellationToken)
    {
        var kind = EnumReader.Read<RegistrationKind>(request.RegistrationKind, "Registration kind");
        var channel = EnumReader.ReadOptional<RegistrationChannel>(request.RegistrationChannel, "Registration channel") ?? (kind == RegistrationKind.BureauAssisted ? RegistrationChannel.Branch : RegistrationChannel.Web);
        var subject = await subjects.ResolveAsync(actorUserId, kind, request.MemberUserId, cancellationToken);
        var location = await bureau.ResolveAsync(actorUserId, kind, request.BranchId, cancellationToken);
        var source = await RequireSourceAsync(request.MemberSourceCode ?? RegistrationPolicy.DefaultSourceCode(kind, channel), cancellationToken);
        return RegistrationPlanFactory.Create(request, kind, channel, subject, actorUserId, source, location);
    }

    public async Task<MemberSource> RequireSourceAsync(string code, CancellationToken cancellationToken) =>
        await registrations.FindSourceByCodeAsync(code, cancellationToken) is { IsActive: true } source ? source : throw MemberErrors.SourceUnavailable();
}
