using System.Collections.Generic;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers.Handlers;

public abstract class AbstractHandler : IHandler
{
    private IHandler? _nexthandler;

    public IHandler NextHandler(IHandler handler)
    {
        _nexthandler = handler;
        return handler;
    }

    public virtual ResultParse Handle(IReadOnlyList<string> tokens)
    {
        if (_nexthandler != null)
        {
            return _nexthandler.Handle(tokens);
        }

        return new ResultParse.FailParse("Unknown command");
    }
}