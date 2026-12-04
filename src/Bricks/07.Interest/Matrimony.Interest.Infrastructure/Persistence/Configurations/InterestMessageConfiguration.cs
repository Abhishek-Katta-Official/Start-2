using Matrimony.DataLayer.Conventions;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matrimony.Interest.Infrastructure.Persistence.Configurations;

public sealed class InterestMessageConfiguration : IEntityTypeConfiguration<InterestMessage>
{
    public void Configure(EntityTypeBuilder<InterestMessage> builder)
    {
        builder.ToTable("InterestMessages");
        builder.Property(message => message.MessageType).StoreAsRequiredString(24);
        builder.Property(message => message.ModerationStatus).StoreAsRequiredString(16);
        builder.Property(message => message.Text).HasMaxLength(InterestMessageRules.AbsoluteMaximumLength).IsRequired();
        builder.Property(message => message.ReasonCode).HasMaxLength(40);
        builder.HasIndex(message => new { message.InterestRequestId, message.SentOn });
    }
}
