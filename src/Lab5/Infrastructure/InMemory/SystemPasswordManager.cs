using Outbound.Models;

namespace Infrastructure.InMemory;

public class SystemPasswordManager : ISystemPasswordManager
{
    private readonly string _password;

    public SystemPasswordManager(string password)
    {
        _password = password;
    }

    public bool CheckSystemPassword(string password)
    {
        return password == _password;
    }
}