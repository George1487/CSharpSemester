using CSharpSemester.Lab4.Core.Parsers.Handlers;

namespace CSharpSemester.Lab4.Core.Parsers.ChainsFactories;

public class DefaultChainFactory : IChainFactory
{
    public IHandler CreateChain()
    {
        var handlerOne = new DisconnectCommandHandler();
        var handlerTwo = new ConsoleFileShowCommandHandler();
        var handlerThree = new FileCopyCommandHandler();
        var handlerFour = new FileDeleteCommandHandler();
        var handlerFive = new FileMoveCommandHandler();
        var handlerSix = new FileRenameCommandHandler();
        var handlerSeven = new LocalConnectCommandHandler();
        var handlerEight = new TreeGotoCommandHandler();
        var handlerNine = new TreeListCommandHandler();
        handlerOne.NextHandler(handlerTwo).NextHandler(handlerThree)
            .NextHandler(handlerFour).NextHandler(handlerFive)
            .NextHandler(handlerSix).NextHandler(handlerSeven)
            .NextHandler(handlerEight).NextHandler(handlerNine);
        return handlerOne;
    }
}