using System;

namespace Core.Models.Sessions;

public abstract record AbstractSession
{
    private AbstractSession() { }

    public sealed record UserSession(Guid Id,
        string BillNumber) : AbstractSession();

    public sealed record AdminSession(Guid Id) : AbstractSession();
}
