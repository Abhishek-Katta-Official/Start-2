namespace Matrimony.Member.Domain.Values;

public sealed record ManagerFlags(bool IsPrimary, bool CanManageMembership, bool CanEditProfile, bool CanReceiveNotifications);
