namespace Inbound.ServicesContracts;

public interface ISessionUseCaseService
{
    SessionUseCaseResult CreateAdminSession(string systemPassword);

    SessionUseCaseResult CreateUserSession(string billNumber, string pin);
}