namespace Core.Services.Sessions;

public abstract record SessionCheckResult
{
    private SessionCheckResult() { }

    public sealed record Failure(string Reason) : SessionCheckResult();

    public sealed record Success(string BillId) : SessionCheckResult();
}