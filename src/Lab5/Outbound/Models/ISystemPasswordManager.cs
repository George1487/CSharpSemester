namespace Outbound.Models;

public interface ISystemPasswordManager
{
    bool CheckSystemPassword(string password);
}