namespace CSharpSemester.Lab1.Objects.ResultChecks;

public abstract record ResultIsValidSpeed
{
    private ResultIsValidSpeed() { }

    public sealed record Success(double Time) : ResultIsValidSpeed;

    public sealed record Failure(double Time) : ResultIsValidSpeed;
}