using System.IO;

namespace CSharpSemester.Lab2.Sinks;

public class FileSink : ISink
{
    private readonly string _filePath;

    public FileSink(string filePath)
    {
        _filePath = filePath;
    }

    public void Send(string text)
    {
        File.WriteAllText(_filePath, text);
    }
}