using System.Collections.Generic;
using CSharpSemester.Lab4.Core.Commands;
using CSharpSemester.Lab4.Core.Parsers.Handlers.Iterators;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers.Handlers;

public class ConsoleFileShowCommandHandler : AbstractHandler
{
    public override ResultParse Handle(IReadOnlyList<string> tokens)
    {
        var it = new TokenIterator(tokens);

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (it.Current() != "file")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (it.Current() != "show")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        string path = it.Current();

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (it.Current() != "-m")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (it.Current() != "console")
        {
            return base.Handle(tokens);
        }

        if (it.MoveNext())
        {
            return base.Handle(tokens);
        }

        return new ResultParse.SuccessParse(new ConsoleFileShowCommand(path));
    }
}