using CSharpSemester.Lab2.ValueObjects;

namespace CSharpSemester.Lab2.Messages;

public record Message(string Title, string MessageBody, PriorityLevel PriorityLevel) { }