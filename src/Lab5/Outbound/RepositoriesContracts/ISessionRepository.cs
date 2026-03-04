using System;
using Outbound.Models;

namespace Outbound.RepositoriesContracts;

public interface ISessionRepository
{
    SessionRecord? GetSession(Guid sessionId);

    void SaveSession(SessionRecord session);
}