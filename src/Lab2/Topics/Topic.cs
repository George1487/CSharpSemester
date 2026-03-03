using System.Collections.Generic;
using CSharpSemester.Lab2.Messages;
using CSharpSemester.Lab2.Recipients;

namespace CSharpSemester.Lab2.Topics;

public class Topic : IRecipient
{
    public string Name { get; }

    private readonly IReadOnlyCollection<IRecipient> _recipients;

    public Topic(string name, IReadOnlyCollection<IRecipient> recipients)
    {
        Name = name;
        _recipients = recipients;
    }

    public void GetMessage(Message message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.GetMessage(message);
        }
    }
}