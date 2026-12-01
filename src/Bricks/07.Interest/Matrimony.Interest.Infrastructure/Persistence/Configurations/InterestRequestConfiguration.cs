using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestRequestConfiguration : IEntityTypeConfiguration<InterestRequest>
{
    public void Configure(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.ToTable("InterestRequests");
        builder.Property(interest => interest.Status).StoreAsRequiredString(16);
        builder.Property(interest => interest.Message).HasMaxLength(InterestRules.MessageMaxLength);
        builder.Ignore(interest => interest.IsSentOnBehalf);
        ConfigureIndexes(builder);
    }

    private static void ConfigureIndexes(EntityTypeBuilder<InterestRequest> builder)
    {
        builder.HasIndex(interest => new { interest.SenderUserId, interest.ReceiverUserId, interest.Status });
        builder.HasIndex(interest => new { interest.ReceiverUserId, interest.Status });
        builder.HasIndex(interest => new { interest.Status, interest.ExpiresOn });
    }
}
