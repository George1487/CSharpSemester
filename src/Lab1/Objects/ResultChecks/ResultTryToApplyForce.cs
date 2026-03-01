namespace CSharpSemester.Lab1.Objects.ResultChecks;

public abstract record ResultTryToApplyForce
{
    private ResultTryToApplyForce() { }

    public sealed record Success(double Time) : ResultTryToApplyForce;

    public sealed record Failure(double Time) : ResultTryToApplyForce;
}