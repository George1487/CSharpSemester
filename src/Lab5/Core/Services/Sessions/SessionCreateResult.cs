using System;

namespace Core.Services.Sessions;

public abstract record SessionCreateResult
{
    private SessionCreateResult() { }

    public sealed record Failure(string Reason) : SessionCreateResult();

    public sealed record Success(Guid SessionId) : SessionCreateResult();
}