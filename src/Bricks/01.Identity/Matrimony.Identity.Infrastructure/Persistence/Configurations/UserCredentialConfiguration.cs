using Matrimony.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Identity.Infrastructure.Persistence.Configurations;

public sealed class UserCredentialConfiguration : IEntityTypeConfiguration<UserCredential>
{
    public void Configure(EntityTypeBuilder<UserCredential> builder)
    {
        builder.ToTable("UserCredentials");
        builder.Property(credential => credential.PasswordHash).HasMaxLength(500).IsRequired();
        builder.Property(credential => credential.PasswordHashAlgorithm).HasMaxLength(50).IsRequired();
        builder.HasIndex(credential => credential.UserId).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}
