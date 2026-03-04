namespace Inbound.Models;

public abstract record InputOperationRecord
{
    private InputOperationRecord() { }

    public sealed record Replenishment(
        string BillNumber,
        decimal Amount,
        decimal BalanceAfter) : InputOperationRecord();

    public sealed record Withdrawal(
        string BillNumber,
        decimal Amount,
        decimal BalanceAfter) : InputOperationRecord();
}