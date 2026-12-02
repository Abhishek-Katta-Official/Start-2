using Matrimony.Member.Domain.Entities;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberHistoryMapper
{
    public static MemberStatusHistoryResponse MapToResponse(this MemberStatusHistory history) =>
        new(history.Id, history.PreviousStatus?.ToString(), history.NewStatus.ToString(), history.ReasonCode, history.Remarks, history.ChangedByUserId, history.ChangedOn, history.CorrelationId);

    public static IReadOnlyList<MemberStatusHistoryResponse> MapToResponses(this IEnumerable<MemberStatusHistory> history) => history.Select(entry => entry.MapToResponse()).ToList();

    public static MemberRegistrationResponse MapToResponse(this MemberRegistration registration, MemberSource? source) =>
        new(registration.Id, registration.MemberId, source?.Code, source?.Name, registration.RegistrationKind.ToString(), registration.RegistrationChannel.ToString(), registration.RegisteredByUserId,
            registration.RegistrationReference, registration.ReferralMemberId, registration.RegisteredOn, registration.RegistrationStatus.ToString(), registration.RegistrationMetadata);

    public static MemberSourceResponse MapToResponse(this MemberSource source) =>
        new(source.Id, source.Code, source.Name, source.Description, source.IsSystemDefined, source.IsActive, source.DisplayOrder);

    public static IReadOnlyList<MemberSourceResponse> MapToResponses(this IEnumerable<MemberSource> sources) => sources.Select(source => source.MapToResponse()).ToList();
}
