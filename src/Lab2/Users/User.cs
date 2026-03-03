using System.Collections.Generic;
using CSharpSemester.Lab2.Messages;
using CSharpSemester.Lab2.ResultTypes;

namespace CSharpSemester.Lab2.Users;

public class User
{
    private readonly Dictionary<Message, ResultGetMessageStatus> _messages = new();

    public IReadOnlyDictionary<Message, ResultGetMessageStatus> UserMessages => _messages;

    public void GetMessage(Message message)
    {
        _messages[message] = new ResultGetMessageStatus.Unread();
    }

    public ResultMark MarkMessageAsRead(Message message)
    {
        ResultGetMessageStatus? status;

        if (!_messages.TryGetValue(message, out status))
        {
            return new ResultMark.Failure();
        }

        if (status is ResultGetMessageStatus.Read)
        {
            return new ResultMark.Failure();
        }

        _messages[message] = new ResultGetMessageStatus.Read();
        return new ResultMark.Success();
    }
}