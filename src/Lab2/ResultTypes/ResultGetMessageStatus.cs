namespace CSharpSemester.Lab2.ResultTypes;

public abstract record ResultGetMessageStatus
{
    private ResultGetMessageStatus() { }

    public sealed record Unread() : ResultGetMessageStatus;

    public sealed record Read() : ResultGetMessageStatus;
}