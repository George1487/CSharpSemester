using CSharpSemester.Lab2.Messages;
using CSharpSemester.Lab2.Users;

namespace CSharpSemester.Lab2.Recipients;

public class UserRecipient : IRecipient
{
    private readonly User _user;

    public UserRecipient(User user)
    {
        _user = user;
    }

    public void GetMessage(Message message)
    {
        _user.GetMessage(message);
    }
}