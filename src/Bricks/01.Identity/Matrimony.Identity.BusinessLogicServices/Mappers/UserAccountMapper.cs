using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.DTOs.Responses;
using Matrimony.Identity.Models.ValueObjects;

namespace Matrimony.Identity.BusinessLogicServices.Mappers;

public static class UserAccountMapper
{
    public static UserAccountResponse MapToResponse(this UserAccount entity) =>
        new(entity.Id, entity.PhoneNumber, entity.Role.ToString(), entity.Status.ToString(), entity.CreatedOn, entity.LastSignInOn);

    public static RegisteredUserResponse MapToRegistered(this (UserAccount User, bool IsExisting) registration) =>
        new(registration.User.MapToResponse() with { LastSignInOn = null }, registration.IsExisting);

    public static CurrentUserResponse MapToCurrentUser(this UserAccount entity, bool hasPassword = false) =>
        new(entity.Id, entity.PhoneNumber, entity.Role.ToString(), entity.Role != UserRole.Member, entity.DisplayName, entity.Email, entity.Status.ToString(), entity.IsEmailVerified, entity.IsPhoneVerified, hasPassword);

    public static UserSummaryResponse MapToSummary(this UserAccount entity) =>
        new(entity.Id, entity.PublicId, entity.DisplayName, entity.Email, entity.PhoneNumber, entity.Role.ToString(), entity.Status.ToString(), entity.IsEmailVerified, entity.IsPhoneVerified, false, entity.LastSignInOn, entity.CreatedOn);

    public static UserAccountStatistics MapToStatistics(this IReadOnlyList<UserAccount> users) =>
        new(users.Count, users.Count(user => user.Status == UserAccountStatus.Active), users.Count(user => user.Status == UserAccountStatus.Locked));

    public static UserAccountStatisticsResponse MapToResponse(this UserAccountStatistics statistics) =>
        new(statistics.TotalCount, statistics.ActiveCount, statistics.ArchivedCount);
}
