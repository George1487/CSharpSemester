namespace CSharpSemester.Lab4.Core.Contexts;

public record ResultMakePath
{
    private ResultMakePath() { }

    public sealed record Success(string Path) : ResultMakePath;

    public sealed record Failure(string Reason) : ResultMakePath;
}