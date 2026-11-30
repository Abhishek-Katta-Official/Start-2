using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class UserAccountMapper
{
    public static UserAccountResponse MapToResponse(this UserAccount entity) =>
        new(entity.Id, entity.PhoneNumber, entity.Role.ToString(), entity.Status.ToString(), entity.CreatedOn, entity.LastSignInOn);

    public static CurrentUserResponse MapToCurrentUser(this UserAccount entity) =>
        new(entity.Id, entity.PhoneNumber, entity.Role.ToString(), entity.Role != UserRole.Member);

    public static UserAccountStatisticsResponse MapToResponse(this UserAccountStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
