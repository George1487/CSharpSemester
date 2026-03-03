using System;
using CSharpSemester.Lab4.Core.Contexts;
using CSharpSemester.Lab4.Core.OutPutters;
using CSharpSemester.Lab4.Core.Parsers;
using CSharpSemester.Lab4.Core.Parsers.ChainsFactories;
using CSharpSemester.Lab4.Core.Parsers.ParseResult;

namespace CSharpSemester.Lab4.Presentation;

public class Programm
{
    public static void Main(string[] args)
    {
        IChainFactory chainFactory = new DefaultChainFactory();
        var parser = new CommandValidityParser(chainFactory);
        IFileSystemContext fileSystemContext = new FileSystemContext(new ConsoleOutPutter(), new PathManager());

        while (true)
        {
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            ResultParse parseResult = parser.Parse(input);
            if (parseResult is ResultParse.SuccessParse success)
            {
                success.Command.Execute(fileSystemContext);
            }
            else if (parseResult is ResultParse.FailParse fail)
            {
                Console.WriteLine(fail.Reason + "\n");
            }
        }
    }
}