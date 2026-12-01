using Matrimony.Identity.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserAccountConfiguration : IEntityTypeConfiguration<UserAccount>
{
    public void Configure(EntityTypeBuilder<UserAccount> builder)
    {
        builder.ToTable("UserAccounts");
        builder.Property(user => user.PhoneNumber).HasMaxLength(16).IsRequired();
        builder.Property(user => user.Role).StoreAsRequiredString();
        builder.Property(user => user.Status).StoreAsRequiredString();
        builder.Ignore(user => user.IsLocked);
        builder.MapIndexesAndSeed();
    }
}
