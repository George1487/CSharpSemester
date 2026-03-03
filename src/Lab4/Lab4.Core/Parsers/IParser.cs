using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers;

public interface IParser
{
    ResultParse Parse(string input);
}