using System;

namespace Outbound.Models;

public record OperationRecord(Guid Id,
    OperationType Type,
    string BillNumber,
    decimal Amount,
    decimal BalanceAfter);