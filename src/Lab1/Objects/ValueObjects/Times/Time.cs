using System;

namespace CSharpSemester.Lab1.Objects.ValueObjects.Times;

public record Time
{
    public double Value { get; }

    public Time(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        Value = value;
    }
}