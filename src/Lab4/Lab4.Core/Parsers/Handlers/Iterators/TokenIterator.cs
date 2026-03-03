using System.Collections.Generic;

namespace CSharpSemester.Lab4.Core.Parsers.Handlers.Iterators;

public class TokenIterator : ITokenIterator
{
    private readonly IReadOnlyList<string> _tokens;

    public int Position { get; private set; }

    public TokenIterator(IReadOnlyList<string> tokens)
    {
        _tokens = tokens;
        Position = -1;
    }

    public string Current()
    {
        return _tokens[Position];
    }

    public bool MoveNext()
    {
        int newPos = Position + 1;
        if (newPos >= _tokens.Count)
        {
            return false;
        }

        Position = newPos;
        return true;
    }

    public void Reset()
    {
        Position = -1;
    }

    public bool HasNext()
    {
        return Position < _tokens.Count - 1;
    }
}