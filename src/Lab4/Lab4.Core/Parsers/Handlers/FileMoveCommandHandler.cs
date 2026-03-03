using System.Collections.Generic;
using CSharpSemester.Lab4.Core.Commands;
using CSharpSemester.Lab4.Core.Parsers.Handlers.Iterators;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers.Handlers;

public class FileMoveCommandHandler : AbstractHandler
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

        if (it.Current() != "move")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        string source = it.Current();

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        string destination = it.Current();

        if (it.MoveNext())
        {
            return base.Handle(tokens);
        }

        return new ResultParse.SuccessParse(new FileMoveCommand(source, destination));
    }
}