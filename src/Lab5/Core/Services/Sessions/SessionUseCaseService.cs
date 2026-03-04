using Inbound.ServicesContracts;

namespace Core.Services.Sessions;

public class SessionUseCaseService : ISessionUseCaseService
{
    private readonly SessionService _sessionService;

    public SessionUseCaseService(SessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public SessionUseCaseResult CreateAdminSession(string systemPassword)
    {
        SessionCreateResult coreResult = _sessionService.CreateAdminSession(systemPassword);
        SessionUseCaseResult result = FromCreateResult(coreResult);
        return result;
    }

    public SessionUseCaseResult CreateUserSession(string billNumber, string pin)
    {
        SessionCreateResult coreResult = _sessionService.CreateUserSession(billNumber, pin);
        SessionUseCaseResult result = FromCreateResult(coreResult);
        return result;
    }

    private SessionUseCaseResult FromCreateResult(SessionCreateResult result)
    {
        if (result is SessionCreateResult.Failure failure)
            return new SessionUseCaseResult.Failure(failure.Reason);

        var success = (SessionCreateResult.Success)result;
        return new SessionUseCaseResult.Success(success.SessionId);
    }
}