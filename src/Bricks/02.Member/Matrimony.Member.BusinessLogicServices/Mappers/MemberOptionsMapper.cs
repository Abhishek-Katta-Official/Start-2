using Matrimony.Member.Domain.Enums;
using Matrimony.Member.DTOs.Responses;

namespace Matrimony.Member.BusinessLogicServices.Mappers;

public static class MemberOptionsMapper
{
    public static MemberOptionsResponse MapToOptions() =>
        new(
            Enum.GetNames<MemberType>(),
            Enum.GetNames<MemberAccountStatus>(),
            Enum.GetNames<RegistrationKind>(),
            Enum.GetNames<RegistrationChannel>(),
            Enum.GetNames<ManagerRelationship>(),
            Enum.GetNames<MemberAccessScope>(),
            Enum.GetNames<ConsentType>(),
            Enum.GetNames<MemberRelationshipType>(),
            Enum.GetNames<DeletionRequestType>(),
            Enum.GetNames<MemberTagCategory>(),
            Enum.GetNames<SequenceResetPeriod>(),
            Enum.GetNames<LifecycleAction>());
}
