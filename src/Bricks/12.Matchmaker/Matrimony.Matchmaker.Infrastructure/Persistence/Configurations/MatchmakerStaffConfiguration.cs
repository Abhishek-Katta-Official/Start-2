using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Matchmaker.Infrastructure.Persistence.Configurations;

public sealed class MatchmakerStaffConfiguration : IEntityTypeConfiguration<MatchmakerStaff>
{
    public void Configure(EntityTypeBuilder<MatchmakerStaff> builder)
    {
        builder.ToTable("MatchmakerStaff");

        builder.Property(entity => entity.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(entity => entity.Status);
        builder.Ignore(entity => entity.IsActive);
        builder.Property(entity => entity.DisplayName).HasMaxLength(100).IsRequired();
        builder.Property(entity => entity.Languages).HasMaxLength(200).IsRequired();
        builder.HasIndex(entity => entity.BranchId);
        builder.HasIndex(entity => entity.UserId);

        builder.HasData(
            new { Id = SeedIdentifiers.LakshmiMatchmaker, TenantId = SeedIdentifiers.SriLakshmiTenant, BranchId = SeedIdentifiers.HyderabadBranch, UserId = SeedIdentifiers.LakshmiUser, DisplayName = "Lakshmi P.", Languages = "Telugu, Hindi, English", YearsOfExperience = 12, Status = MatchmakerStaffStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
            new { Id = SeedIdentifiers.KiranMatchmaker, TenantId = SeedIdentifiers.SriLakshmiTenant, BranchId = SeedIdentifiers.KarimnagarBranch, UserId = SeedIdentifiers.KiranUser, DisplayName = "Kiran V.", Languages = "Telugu, English", YearsOfExperience = 7, Status = MatchmakerStaffStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false },
            new { Id = SeedIdentifiers.AnithaMatchmaker, TenantId = SeedIdentifiers.SriLakshmiTenant, BranchId = SeedIdentifiers.BengaluruBranch, UserId = SeedIdentifiers.AnithaUser, DisplayName = "Anitha R.", Languages = "Kannada, Telugu, English", YearsOfExperience = 9, Status = MatchmakerStaffStatus.Active, CreatedOn = SeedIdentifiers.SeededOn, CreatedBy = "seed", IsDeleted = false });
    }
}
