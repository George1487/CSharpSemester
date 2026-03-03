using CSharpSemester.Lab4.Core.Commands;

namespace CSharpSemester.Lab4.Core.Parsers.ParseResult;

public abstract record ResultParse
{
    private ResultParse() { }

    public sealed record SuccessParse(ICommand Command) : ResultParse();

    public sealed record FailParse(string Reason) : ResultParse();
}