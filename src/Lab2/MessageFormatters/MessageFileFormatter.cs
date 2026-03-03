using System.IO;

namespace CSharpSemester.Lab2.MessageFormatters;

public class MessageFileFormatter : IMessageFormatter
{
    private readonly string _filePath;

    public MessageFileFormatter(string filePath)
    {
        _filePath = filePath;
    }

    public void WriteTitle(string title)
    {
        File.AppendAllText(_filePath, title);
    }

    public void WriteBody(string body)
    {
        File.AppendAllText(_filePath, body);
    }
}