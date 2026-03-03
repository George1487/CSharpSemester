using System;

namespace CSharpSemester.Lab2.MessageFormatters;

public class MessageConsoleFormatter : IMessageFormatter
{
    public void WriteTitle(string title)
    {
        Console.WriteLine(title);
    }

    public void WriteBody(string body)
    {
        Console.WriteLine(body);
    }
}