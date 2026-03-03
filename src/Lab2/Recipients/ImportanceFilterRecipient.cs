using CSharpSemester.Lab2.Messages;
using CSharpSemester.Lab2.ValueObjects;

namespace CSharpSemester.Lab2.Recipients;

public class ImportanceFilterRecipient : IRecipient
{
    private readonly PriorityLevel _priorityLevel;
    private readonly IRecipient _recipient;

    public ImportanceFilterRecipient(PriorityLevel priorityLevel, IRecipient recipient)
    {
        _priorityLevel = priorityLevel;
        _recipient = recipient;
    }

    public void GetMessage(Message message)
    {
        if (message.PriorityLevel.Value >= _priorityLevel.Value)
        {
            _recipient.GetMessage(message);
        }
    }
}