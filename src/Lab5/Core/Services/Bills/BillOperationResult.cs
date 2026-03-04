namespace Core.Services.Bills;

public abstract record BillOperationResult
{
    private BillOperationResult() { }

    public sealed record Success(decimal Amount) : BillOperationResult();

    public sealed record Failure(string Reason) : BillOperationResult();
}