namespace CSharpSemester.Lab4.Core.Parsers.Handlers.Iterators;

public interface ITokenIterator
{
    string Current();

    bool MoveNext();

    void Reset();

    bool HasNext();
}