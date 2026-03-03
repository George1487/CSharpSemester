using System;

namespace CSharpSemester.Lab3.ValueObjects;

public record Damage
{
    public Damage(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }

    public int Value { get; }
}