using System;

namespace Core.Models.Operations;

public abstract record Operation
{
    private Operation() { }

    public sealed record Replenishment(
        Guid Id,
        string BillNumber,
        decimal Amount,
        decimal BalanceAfter) : Operation();

    public sealed record Withdrawal(
        Guid Id,
        string BillNumber,
        decimal Amount,
        decimal BalanceAfter) : Operation();
}
