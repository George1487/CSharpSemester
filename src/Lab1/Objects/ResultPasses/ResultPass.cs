namespace CSharpSemester.Lab1.Objects.ResultPasses;

public abstract record ResultPass
{
    private ResultPass() { }

    public sealed record Success(double Time) : ResultPass;

    public sealed record Failure(double Time) : ResultPass;
}