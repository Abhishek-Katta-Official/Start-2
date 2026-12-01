using Matrimony.DataLayer.Conventions;
using Matrimony.Identity.Domain.Entities;
using Matrimony.Identity.Infrastructure.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    public void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
    {
        builder.ToTable("UserRoles");
        builder.Property(assignment => assignment.ScopeType).StoreAsRequiredString(16);
        builder.HasIndex(assignment => assignment.UserId);
        builder.HasIndex(assignment => assignment.RoleId);
        builder.HasData(AccessControlSeed.StaffAssignments());
    }
}
