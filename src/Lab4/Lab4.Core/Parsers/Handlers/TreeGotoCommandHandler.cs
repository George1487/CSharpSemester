using System.Collections.Generic;
using CSharpSemester.Lab4.Core.Commands;
using CSharpSemester.Lab4.Core.Parsers.Handlers.Iterators;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers.Handlers;

public class TreeGotoCommandHandler : AbstractHandler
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

        if (it.Current() != "goto")
        {
            return base.Handle(tokens);
        }

        if (!it.MoveNext())
        {
            return base.Handle(tokens);
        }

        string path = it.Current();

        if (it.MoveNext())
        {
            return base.Handle(tokens);
        }

        return new ResultParse.SuccessParse(new TreeGotoCommand(path));
    }
}