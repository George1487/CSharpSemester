using CSharpSemester.Lab4.Core.Parsers.Handlers;

namespace CSharpSemester.Lab4.Core.Parsers.ChainsFactories;

public interface IChainFactory
{
    IHandler CreateChain();
}