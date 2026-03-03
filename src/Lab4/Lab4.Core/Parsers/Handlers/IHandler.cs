using System.Collections.Generic;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers.Handlers;

public interface IHandler
{
    IHandler NextHandler(IHandler handler);

    ResultParse Handle(IReadOnlyList<string> tokens);
}