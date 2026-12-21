using System.Collections;
using Pure.Chart.Model.HashCodes.Tests.Doubles;
using Pure.Primitives.String.Operations;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.Model.HashCodes.Tests;

public sealed record ChartHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "498791991C86C93F7189415B38393422DD379B73E4966AA00E3D98C39F0F1D98",
            new HexString(
                new ChartHash(
                    new Chart(
                        new String("dfinvhj"),
                        new String("dfvmnkj"),
                        new ChartType(new String("dfvsnkji")),
                        new Axis(new String("wesdiokj")),
                        new Axis(new String("dfvmkoj")),
                        [
                            new FakeChartSeries(
                                new String("wesdoijf"),
                                new String("sdnijkufv"),
                                new String("qwmkioda"),
                                new String("solid"),
                                new String("#1F77B4")
                            ),
                            new FakeChartSeries(
                                new String("dfjuipovb"),
                                new String("qwnbhjklde"),
                                new String("fdvjbkgio"),
                                new String("dashed"),
                                new String("#FF7F0E")
                            ),
                        ]
                    )
                )
            ).TextValue
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new ChartHash(
            new Chart(
                new String("dfinvhj"),
                new String("dfvmnkj"),
                new ChartType(new String("dfvsnkji")),
                new Axis(new String("wesdiokj")),
                new Axis(new String("dfvmkoj")),
                [
                    new FakeChartSeries(
                        new String("wesdoijf"),
                        new String("sdnijkufv"),
                        new String("qwmkioda"),
                        new String("solid"),
                        new String("#1F77B4")
                    ),
                    new FakeChartSeries(
                        new String("dfjuipovb"),
                        new String("qwnbhjklde"),
                        new String("fdvjbkgio"),
                        new String("dashed"),
                        new String("#FF7F0E")
                    ),
                ]
            )
        );

        ICollection<byte> bytes = [with(32)];

        foreach (object b in hash)
        {
            bytes.Add((byte)b);
        }

        Assert.Equal(
            "498791991C86C93F7189415B38393422DD379B73E4966AA00E3D98C39F0F1D98",
            Convert.ToHexString([.. bytes])
        );
    }
}
