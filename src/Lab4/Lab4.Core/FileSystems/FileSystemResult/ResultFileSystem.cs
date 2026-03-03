namespace CSharpSemester.Lab4.Core.FileSystems.FileSystemResult;

public abstract record ResultFileSystem
{
    private ResultFileSystem() { }

    public sealed record Success(string Result) : ResultFileSystem;

    public sealed record Failure(string Reason) : ResultFileSystem;
}