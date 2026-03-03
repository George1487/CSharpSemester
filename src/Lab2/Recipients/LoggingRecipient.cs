using System;
using CSharpSemester.Lab2.Messages;
using CSharpSemester.Lab2.Sinks;

namespace CSharpSemester.Lab2.Recipients;

public class LoggingRecipient : IRecipient
{
    private readonly IRecipient _recipient;

    private readonly ISink _sink;

    public LoggingRecipient(IRecipient recipient, ISink sink)
    {
        _recipient = recipient;
        _sink = sink;
    }

    public void GetMessage(Message message)
    {
        _sink.Send($"{message.Title}{Environment.NewLine}{message.MessageBody}");
        _recipient.GetMessage(message);
    }
}