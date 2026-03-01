using System;

namespace CSharpSemester.Lab1.Objects.ValueObjects.SpeedLimits;

public class SpeedLimit
{
    public double Value { get; }

    public SpeedLimit(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        Value = value;
    }
}