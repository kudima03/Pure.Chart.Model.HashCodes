using System.Collections;
using Pure.Chart.Model.Abstractions;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;

namespace Pure.Chart.Model.HashCodes;

public sealed record ChartSeriesHash : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        142,
        65,
        156,
        1,
        109,
        170,
        226,
        118,
        166,
        39,
        114,
        109,
        64,
        11,
        90,
        187,
    ];

    private readonly IChartSeries _series;

    public ChartSeriesHash(IChartSeries series)
    {
        _series = series;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new DeterminedHash(
            TypePrefix
                .Concat(new DeterminedHash(_series.Legend))
                .Concat(new DeterminedHash(_series.XAxisSource))
                .Concat(new DeterminedHash(_series.YAxisSource))
                .Concat(new DeterminedHash(_series.LineType))
                .Concat(new DeterminedHash(_series.Color))
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
