namespace CSharpSemester.Lab2.MessageFormatters;

public class MarkdownFormatter : IMessageFormatter
{
    private readonly IMessageFormatter _inner;

    public MarkdownFormatter(IMessageFormatter inner)
    {
        _inner = inner;
    }

    public void WriteTitle(string title)
    {
        _inner.WriteTitle("# " + title);
    }

    public void WriteBody(string body)
    {
        _inner.WriteBody(body);
    }
}