using System;

namespace Outbound.Models;

public record SessionRecord(Guid Id, SessionType Type, string? BillNumber);

public enum SessionType
{
    User,
    Admin,
}