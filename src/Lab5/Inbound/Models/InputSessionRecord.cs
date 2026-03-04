using System;

namespace Inbound.Models;

public abstract record InputSessionRecord
{
    private InputSessionRecord() { }

    public sealed record UserSession(Guid Id,
        string BillNumber) : InputSessionRecord();

    public sealed record AdminSession(Guid Id) : InputSessionRecord();
}