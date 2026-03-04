using System;
using Outbound.Models;
using Outbound.RepositoriesContracts;

namespace Core.Services.Sessions;

public class SessionService
{
    private readonly ISessionRepository _sessionRepository;

    private readonly IBillRepository _billRepository;

    private readonly ISystemPasswordManager _systemPasswordManager;

    public SessionService(
        ISessionRepository sessionRepository,
        IBillRepository billRepository,
        ISystemPasswordManager systemPasswordManager)
    {
        _sessionRepository = sessionRepository;
        _billRepository = billRepository;
        _systemPasswordManager = systemPasswordManager;
    }

    public SessionCreateResult CreateUserSession(string billId, string pin)
    {
        BillRecord? bill = _billRepository.GetBill(billId);
        if (bill == null)
            return new SessionCreateResult.Failure("Bill not found");

        if (bill.Pin != pin)
            return new SessionCreateResult.Failure("Wrong pin");

        var sessionId = Guid.NewGuid();
        var session = new SessionRecord(sessionId, SessionType.User, billId);
        _sessionRepository.SaveSession(session);
        return new SessionCreateResult.Success(sessionId);
    }

    public SessionCreateResult CreateAdminSession(string password)
    {
        if (!_systemPasswordManager.CheckSystemPassword(password))
            return new SessionCreateResult.Failure("Wrong password");

        var sessionId = Guid.NewGuid();
        var session = new SessionRecord(sessionId, SessionType.Admin, null);
        _sessionRepository.SaveSession(session);
        return new SessionCreateResult.Success(sessionId);
    }

    public SessionCheckResult CheckUserSession(Guid sessionId)
    {
        SessionRecord? session = _sessionRepository.GetSession(sessionId);
        if (session == null)
            return new SessionCheckResult.Failure("Session not found");

        if (session.Type == SessionType.User && session.BillNumber != null)
            return new SessionCheckResult.Success(session.BillNumber);

        return new SessionCheckResult.Failure("This session does not grant rights");
    }

    public SessionCheckResult CheckAdminSession(Guid sessionId)
    {
        SessionRecord? session = _sessionRepository.GetSession(sessionId);
        if (session == null)
            return new SessionCheckResult.Failure("Session not found");

        if (session.Type == SessionType.Admin)
            return new SessionCheckResult.Success(" ");

        return new SessionCheckResult.Failure("This session does not grant rights");
    }
}