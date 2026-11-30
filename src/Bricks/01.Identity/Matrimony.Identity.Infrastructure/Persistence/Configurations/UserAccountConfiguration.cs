using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Domain.Enums;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> builder)
    {
        builder.ToTable("UserAccounts");

        builder.Property(user => user.PhoneNumber).HasMaxLength(16).IsRequired();
        builder.HasIndex(user => user.PhoneNumber).IsUnique();
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(user => user.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(user => user.Status);
        builder.Ignore(user => user.IsLocked);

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
