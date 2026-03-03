using System;

namespace CSharpSemester.Lab2.Sinks;

public class ConsoleSink : ISink
{
    public void Send(string text)
    {
        Console.WriteLine(text);
    }
}