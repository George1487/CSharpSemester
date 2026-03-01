using System;

namespace CSharpSemester.Lab1.Objects.ValueObjects.Distances;

public record Distance
{
    public double Value { get; }

    public Distance(double distance)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(distance);
        Value = distance;
    }
}