using Matrimony.DataLayer.History;

namespace Matrimony.History.Tests;

public sealed class FieldValueRoundTripTests
{
    [Fact]
    public void RestoresDateOnlyFromItsRecordedText()
    {
        var recorded = FieldValueFormatter.Format(new DateOnly(1995, 8, 14));

        Assert.Equal("1995-08-14", recorded);
        Assert.Equal(new DateOnly(1995, 8, 14), FieldValueParser.Parse(recorded, typeof(DateOnly?)));
    }

    [Fact]
    public void RestoresEnumsAndNumbers()
    {
        Assert.Equal(DayOfWeek.Friday, FieldValueParser.Parse(FieldValueFormatter.Format(DayOfWeek.Friday), typeof(DayOfWeek)));
        Assert.Equal(178, FieldValueParser.Parse(FieldValueFormatter.Format(178), typeof(int?)));
    }

    [Fact]
    public void RestoresListsRecordedAsJson()
    {
        var recorded = FieldValueFormatter.Format(new List<string> { "Hindu", "Jain" });

        Assert.Equal(new List<string> { "Hindu", "Jain" }, FieldValueParser.Parse(recorded, typeof(List<string>)));
    }

    [Fact]
    public void RestoresEmptyValuesAsNull()
    {
        Assert.Null(FieldValueFormatter.Format(null));
        Assert.Null(FieldValueParser.Parse(null, typeof(string)));
    }
}
