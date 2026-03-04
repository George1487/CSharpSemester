using System;
using Outbound.Models;
using Outbound.RepositoriesContracts;
using System.Collections.Concurrent;

namespace Infrastructure.InMemory;

public class InMemorySessionRepository : ISessionRepository
{
    private readonly ConcurrentDictionary<Guid, SessionRecord> _sessions = new();

    public SessionRecord? GetSession(Guid sessionId)
    {
        _sessions.TryGetValue(sessionId, out SessionRecord? session);
        return session;
    }

    public void SaveSession(SessionRecord session)
    {
        _sessions[session.Id] = session;
    }
}