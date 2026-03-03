using System.Collections.Generic;
using CSharpSemester.Lab2.Messages;

namespace CSharpSemester.Lab2.Recipients;

public class GroupRecipient : IRecipient
{
    private readonly IReadOnlyCollection<IRecipient> _recipients;

    public GroupRecipient(IReadOnlyCollection<IRecipient> recipients)
    {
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