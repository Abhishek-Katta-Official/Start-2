using Matrimony.Member.Domain.Entities;
using Matrimony.DataLayer.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Member.Infrastructure.Persistence.Configurations;

public sealed class MemberDeletionRequestConfiguration : IEntityTypeConfiguration<MemberDeletionRequest>
{
    public void Configure(EntityTypeBuilder<MemberDeletionRequest> builder)
    {
        builder.ToTable("MemberDeletionRequests");
        builder.Property(request => request.RequestType).StoreAsRequiredString(30);
        builder.Property(request => request.Status).StoreAsRequiredString(30);
        builder.Property(request => request.StatusBeforeRequest).StoreAsRequiredString(30);
        builder.Property(request => request.ReasonCode).HasMaxLength(50).IsRequired();
        builder.MapIndexes();
    }
}
