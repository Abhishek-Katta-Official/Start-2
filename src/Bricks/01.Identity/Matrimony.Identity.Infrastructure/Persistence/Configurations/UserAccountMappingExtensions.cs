using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public static class UserAccountMappingExtensions
{
    public static void MapIndexesAndSeed(this EntityTypeBuilder<UserAccount> builder)
    {
        builder.HasIndex(user => user.PhoneNumber).IsUnique();
        builder.HasIndex(user => user.Status);
        builder.HasData(
            SeedStaff(SeedIdentifiers.PlatformAdminUser, "+919000000000", UserRole.PlatformAdmin),
            SeedStaff(SeedIdentifiers.LakshmiUser, "+919000000001", UserRole.Matchmaker),
            SeedStaff(SeedIdentifiers.KiranUser, "+919000000002", UserRole.Matchmaker),
            SeedStaff(SeedIdentifiers.AnithaUser, "+919000000003", UserRole.Matchmaker));
    }

    private static object SeedStaff(Guid id, string phoneNumber, UserRole role) => new
    {
        Id = id,
        PhoneNumber = phoneNumber,
        Role = role,
        Status = UserAccountStatus.Active,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false,
    };
}
