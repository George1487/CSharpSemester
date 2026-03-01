namespace CSharpSemester.Lab1.Objects.ResultChecks;

public abstract record ResultCheckSpeedLimit
{
    private ResultCheckSpeedLimit() { }

    public sealed record Success(double Time) : ResultCheckSpeedLimit;

    public sealed record Failure(double Time) : ResultCheckSpeedLimit;
}