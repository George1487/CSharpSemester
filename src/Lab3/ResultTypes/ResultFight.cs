namespace CSharpSemester.Lab3.ResultTypes;

public abstract record ResultFight
{
    private ResultFight() { }

    public sealed record Win(int Number) : ResultFight;

    public sealed record Draw() : ResultFight;
}