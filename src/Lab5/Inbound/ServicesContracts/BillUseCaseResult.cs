namespace Inbound.ServicesContracts;

public abstract record BillUseCaseResult
{
    private BillUseCaseResult() { }

    public sealed record Success(decimal Amount) : BillUseCaseResult();

    public sealed record Failure(string Reason) : BillUseCaseResult();
}