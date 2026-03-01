using System;

namespace CSharpSemester.Lab1.Objects.ValueObjects.Accuracies;

public record Accuracy
{
    public double Value { get; }

    public Accuracy(double value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value);
        Value = value;
    }
}