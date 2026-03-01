using System;

namespace CSharpSemester.Lab1.Objects.ValueObjects.MaximumPermissibleForces;

public record MaximumPermissibleForce
{
    public double Value { get; }

    public MaximumPermissibleForce(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }
}