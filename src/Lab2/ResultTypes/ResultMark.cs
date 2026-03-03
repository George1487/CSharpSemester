namespace CSharpSemester.Lab2.ResultTypes;

public abstract record ResultMark
{
    private ResultMark() { }

    public sealed record Success() : ResultMark;

    public sealed record Failure() : ResultMark;
}