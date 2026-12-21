using System.Collections;
using Pure.Primitives.String.Operations;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.Model.HashCodes.Tests;

public sealed record ChartTypeHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "0DBA5DE16668D3DF160A5E02419467531DAE671FE93B272B8CCE829957C57A93",
            new HexString(
                new ChartTypeHash(new ChartType(new String("fhbnuiglvj")))
            ).TextValue
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new ChartTypeHash(new ChartType(new String("fhbnuiglvj")));

        ICollection<byte> bytes = [with(32)];

        foreach (object b in hash)
        {
            bytes.Add((byte)b);
        }

        Assert.Equal(
            "0DBA5DE16668D3DF160A5E02419467531DAE671FE93B272B8CCE829957C57A93",
            Convert.ToHexString([.. bytes])
        );
    }
}
