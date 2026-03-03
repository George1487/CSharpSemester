using System;

namespace CSharpSemester.Lab2.ValueObjects;

public class PriorityLevel
{
    public int Value { get; }

    public PriorityLevel(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        Value = value;
    }
}