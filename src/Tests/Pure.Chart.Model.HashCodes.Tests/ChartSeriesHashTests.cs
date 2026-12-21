using System.Collections;
using Pure.Chart.Model.HashCodes.Tests.Doubles;
using Pure.Primitives.String.Operations;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.Model.HashCodes.Tests;

public sealed record ChartSeriesHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "B1F11A38984E09CA738BD15394E7406151264AA63019F4AE021700154DDB2FE6",
            new HexString(
                new ChartSeriesHash(
                    new FakeChartSeries(
                        new String("rtfgnbhju"),
                        new String("efrhisuyodn"),
                        new String("dfvbjnkhil"),
                        new String("dashed"),
                        new String("#1F77B4")
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void LineTypeAffectsHash()
    {
        Assert.NotEqual(
            new HexString(
                new ChartSeriesHash(
                    new FakeChartSeries(
                        new String("rtfgnbhju"),
                        new String("efrhisuyodn"),
                        new String("dfvbjnkhil"),
                        new String("solid"),
                        new String("#1F77B4")
                    )
                )
            ).TextValue,
            new HexString(
                new ChartSeriesHash(
                    new FakeChartSeries(
                        new String("rtfgnbhju"),
                        new String("efrhisuyodn"),
                        new String("dfvbjnkhil"),
                        new String("dotted"),
                        new String("#1F77B4")
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void ColorAffectsHash()
    {
        Assert.NotEqual(
            new HexString(
                new ChartSeriesHash(
                    new FakeChartSeries(
                        new String("rtfgnbhju"),
                        new String("efrhisuyodn"),
                        new String("dfvbjnkhil"),
                        new String("dashed"),
                        new String("#1F77B4")
                    )
                )
            ).TextValue,
            new HexString(
                new ChartSeriesHash(
                    new FakeChartSeries(
                        new String("rtfgnbhju"),
                        new String("efrhisuyodn"),
                        new String("dfvbjnkhil"),
                        new String("dashed"),
                        new String("#FF7F0E")
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new ChartSeriesHash(
            new FakeChartSeries(
                new String("rtfgnbhju"),
                new String("efrhisuyodn"),
                new String("dfvbjnkhil"),
                new String("dashed"),
                new String("#1F77B4")
            )
        );

        ICollection<byte> bytes = [with(32)];

        foreach (object b in hash)
        {
            bytes.Add((byte)b);
        }

        Assert.Equal(
            "B1F11A38984E09CA738BD15394E7406151264AA63019F4AE021700154DDB2FE6",
            Convert.ToHexString([.. bytes])
        );
    }
}
