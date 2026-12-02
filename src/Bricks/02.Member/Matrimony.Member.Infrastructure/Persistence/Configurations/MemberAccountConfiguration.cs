using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberAccountConfiguration : IEntityTypeConfiguration<MemberAccount>
{
    public void Configure(EntityTypeBuilder<MemberAccount> builder)
    {
        builder.ToTable("MemberAccounts");
        builder.MapColumns();
        builder.HasIndex(member => member.UserId).IsUnique();
        builder.HasIndex(member => member.PublicId).IsUnique();
        builder.HasIndex(member => member.MemberNumber).IsUnique();
        builder.HasIndex(member => new { member.Status, member.MemberType, member.RegisteredOn });
    }
}
