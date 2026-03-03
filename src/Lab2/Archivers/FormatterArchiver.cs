using CSharpSemester.Lab2.MessageFormatters;
using CSharpSemester.Lab2.Messages;

namespace CSharpSemester.Lab2.Archivers;

public class FormatterArchiver : IArchiver
{
    private readonly IMessageFormatter _formatter;

    public FormatterArchiver(IMessageFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Archive(Message message)
    {
        _formatter.WriteTitle(message.Title);
        _formatter.WriteBody(message.MessageBody);
    }
}