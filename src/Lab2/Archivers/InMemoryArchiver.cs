using System.Collections.Generic;
using CSharpSemester.Lab2.Messages;

namespace CSharpSemester.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    private readonly List<Message> _messages = [];

    public void Archive(Message message)
    {
        _messages.Add(message);
    }
}