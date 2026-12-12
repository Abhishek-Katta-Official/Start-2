using Matrimony.Identity.Domain.Catalogue;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.Identity.Infrastructure.Persistence.Seeds;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public static class UserAccountMappingExtensions
{
    public static void MapColumns(this EntityTypeBuilder<UserAccount> builder)
    {
        builder.Property(user => user.PublicId).HasDefaultValueSql("NEWID()");
        builder.Property(user => user.PhoneNumber).HasMaxLength(16);
        builder.Property(user => user.Email).HasMaxLength(255);
        builder.Property(user => user.DisplayName).HasMaxLength(150);
        builder.Property(user => user.StatusReason).HasMaxLength(300);
    }

    public static void MapIndexesAndSeed(this EntityTypeBuilder<UserAccount> builder)
    {
        builder.HasIndex(user => user.PhoneNumber).IsUnique().HasFilter("[PhoneNumber] IS NOT NULL");
        builder.HasIndex(user => user.PublicId).IsUnique();
        builder.HasIndex(user => user.Status);
        builder.HasIndex(user => user.LastActiveOn);
        builder.HasData(StaffSeed.Members.Select(staff => SeedStaff(staff.UserId, staff.Phone, staff.DisplayName, LegacyRoleMapping.ResolvePrimaryRole([staff.RoleCode]))));
    }

    private static object SeedStaff(Guid id, string phoneNumber, string displayName, UserRole role) => new
    {
        Id = id,
        PublicId = DeterministicId.From("user", id.ToString()),
        DisplayName = displayName,
        PhoneNumber = phoneNumber,
        Role = role,
        Status = UserAccountStatus.Active,
        IsEmailVerified = false,
        IsPhoneVerified = true,
        FailedLoginCount = 0,
        CreatedOn = SeedIdentifiers.SeededOn,
        CreatedBy = "seed",
        IsDeleted = false,
    };
}
