using CSharpSemester.Lab2.Messages;

namespace CSharpSemester.Lab2.Recipients;

public interface IRecipient
{
    void GetMessage(Message message);
}