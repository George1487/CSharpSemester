using System;

namespace CSharpSemester.Lab1.Objects.ValueObjects.Weights;

public record Weight
{
    public double Value { get; }

    public Weight(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        Value = value;
    }
}