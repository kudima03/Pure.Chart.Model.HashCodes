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
            "465BF5DB60CAA08B70B6E96420846B8BBD12C8601630A772CE49F474227AC6EF",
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
            "465BF5DB60CAA08B70B6E96420846B8BBD12C8601630A772CE49F474227AC6EF",
            Convert.ToHexString([.. bytes])
        );
    }
}
