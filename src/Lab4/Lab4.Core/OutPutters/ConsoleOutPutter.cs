using System;

namespace CSharpSemester.Lab4.Core.OutPutters;

public class ConsoleOutPutter : IOutPutter
{
    public void Write(string text)
    {
        Console.WriteLine(text + "\n");
    }
}