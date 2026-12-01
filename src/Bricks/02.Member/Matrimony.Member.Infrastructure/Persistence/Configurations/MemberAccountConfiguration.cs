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
        builder.MapEnumColumns();
        builder.HasIndex(member => member.UserId).IsUnique();
        builder.HasIndex(member => member.MatchmakerId);
        builder.HasIndex(member => member.Status);
    }
}
