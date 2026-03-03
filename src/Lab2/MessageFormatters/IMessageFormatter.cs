namespace CSharpSemester.Lab2.MessageFormatters;

public interface IMessageFormatter
{
    void WriteTitle(string title);

    void WriteBody(string body);
}