using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.Domain.Enums;
using Matrimony.SharedKernel;
using Matrimony.SharedKernel.History;

namespace Matrimony.History.Tests;

public sealed class FieldChangeRecordTests
{
    private static readonly FieldChange Change = new(
        "ProfileDbContext", "Matrimony.Profile.Domain.Entities.MemberProfile", Guid.NewGuid(), Guid.NewGuid(),
        "Basic.LastName", "Teja", "Tej", "staff-user", DateTimeOffset.UtcNow);

    [Fact]
    public void RecordsTheChangeWithItsShortAreaName()
    {
        var record = FieldChangeRecord.Record(Change);

        Assert.Equal("MemberProfile", record.Area);
        Assert.Equal(FieldChangeStatus.Recorded, record.Status);
        Assert.Equal(Change, record.ToFieldChange());
    }

    [Fact]
    public void RefusesToRevertTheSameChangeTwice()
    {
        var record = FieldChangeRecord.Record(Change);
        record.MarkReverted(Guid.NewGuid(), DateTimeOffset.UtcNow);

        var error = Assert.Throws<BusinessRuleException>(() => record.MarkReverted(Guid.NewGuid(), DateTimeOffset.UtcNow));
        Assert.Equal("history.already_reverted", error.Code);
    }
}
