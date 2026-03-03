using System;
using System.Collections.Generic;
using System.Linq;
using CSharpSemester.Lab2.Messages;
using CSharpSemester.Lab2.NotificationSystems;

namespace CSharpSemester.Lab2.Recipients;

public class SystemRecipient : IRecipient
{
    private readonly INotificationSystem _notificationSystem;
    private readonly IReadOnlyCollection<string> _words;

    public SystemRecipient(INotificationSystem notificationSystem, IReadOnlyCollection<string> words)
    {
        _notificationSystem = notificationSystem;
        _words = words;
    }

    public void GetMessage(Message message)
    {
        if (_words.Any(word =>
                !string.IsNullOrWhiteSpace(word) &&
                message.MessageBody.Contains(word, StringComparison.OrdinalIgnoreCase)))
        {
            _notificationSystem.Notify();
        }
    }
}