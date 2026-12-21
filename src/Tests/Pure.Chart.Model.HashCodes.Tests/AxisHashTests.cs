using System.Collections;
using Pure.Primitives.String.Operations;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.Model.HashCodes.Tests;

public sealed record AxisHashTests
{
    [Fact]
    public void Determined()
    {
        Assert.Equal(
            "3521D3DEBC7CC072B6E89424E953886027D7BF9EEB39B46471835ED655CA6B7E",
            new HexString(new AxisHash(new Axis(new String("fhbnuiglvj")))).TextValue
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IEnumerable hash = new AxisHash(new Axis(new String("fhbnuiglvj")));

        ICollection<byte> bytes = [with(32)];

        foreach (object b in hash)
        {
            bytes.Add((byte)b);
        }

        Assert.Equal(
            "3521D3DEBC7CC072B6E89424E953886027D7BF9EEB39B46471835ED655CA6B7E",
            Convert.ToHexString([.. bytes])
        );
    }
}
