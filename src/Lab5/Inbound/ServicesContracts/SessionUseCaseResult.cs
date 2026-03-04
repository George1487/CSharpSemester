using System;

namespace Inbound.ServicesContracts;

public abstract record SessionUseCaseResult
{
    private SessionUseCaseResult() { }

    public sealed record Failure(string Reason) : SessionUseCaseResult();

    public sealed record Success(Guid SessionId) : SessionUseCaseResult();
}