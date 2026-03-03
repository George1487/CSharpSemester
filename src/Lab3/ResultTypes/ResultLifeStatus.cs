namespace CSharpSemester.Lab3.ResultTypes;

public abstract record ResultLifeStatus
{
    private ResultLifeStatus() { }

    public sealed record Dead() : ResultLifeStatus;

    public sealed record Alive() : ResultLifeStatus;
}