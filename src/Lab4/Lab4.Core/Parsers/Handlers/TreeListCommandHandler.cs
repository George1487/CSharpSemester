using System.Collections.Generic;
using CSharpSemester.Lab4.Core.Commands;
using CSharpSemester.Lab4.Core.Parsers.Handlers.Iterators;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers.Handlers;

public class TreeListCommandHandler : AbstractHandler
{
    public override ResultParse Handle(IReadOnlyList<string> tokens)
    {
        var it = new TokenIterator(tokens);

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (it.Current() != "tree")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (it.Current() != "list")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (it.Current() != "-d")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        if (!int.TryParse(it.Current(), out int value))
        {
            return base.Handle(tokens);
        }

        if (value < 0)
        {
            return base.Handle(tokens);
        }

        if (it.MoveNext())
        {
            return base.Handle(tokens);
        }

        return new ResultParse.SuccessParse(new TreeListCommand(value));
    }
}