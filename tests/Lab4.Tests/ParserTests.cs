using CSharpSemester.Lab4.Core.Parsers;
using CSharpSemester.Lab4.Core.Parsers.ChainsFactories;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;
using Xunit;

namespace CSharpSemester.Lab4.Tests;

public class ParserTests
{
    [Fact]
    public void Parser_ShouldSendFail_WhenUnknownCommand()
    {
        // arrange
        var parser = new CommandValidityParser(new DefaultChainFactory());

        // act
        ResultParse resultParse = parser.Parse("Unknown command");

        // assert
        Assert.IsType<ResultParse.FailParse>(resultParse);
    }

    [Fact]
    public void Parser_ShouldSendSuccess_WhenCorrectCommand()
    {
        // arrange
        var parser = new CommandValidityParser(new DefaultChainFactory());

        // act
        ResultParse resultParse = parser.Parse("connect /correctPath");

        // assert
        Assert.IsType<ResultParse.SuccessParse>(resultParse);
    }
}