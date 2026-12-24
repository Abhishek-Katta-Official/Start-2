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
        builder.MapIndexes();
    }
}
