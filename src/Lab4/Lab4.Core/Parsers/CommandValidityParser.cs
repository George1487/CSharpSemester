using System;
using System.Collections.Generic;
using CSharpSemester.Lab4.Core.Parsers.ChainsFactories;
using CSharpSemester.Lab4.Core.Parsers.Handlers;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Core.Parsers;

public class CommandValidityParser : IParser
{
    private readonly IChainFactory _chainFactory;

    private IReadOnlyList<string> _tokens = [];

    public CommandValidityParser(IChainFactory chainFactory)
    {
        _chainFactory = chainFactory;
    }

    public ResultParse Parse(string input)
    {
        _tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        IHandler handler = _chainFactory.CreateChain();
        ResultParse result = handler.Handle(_tokens);
        return result;
    }
}